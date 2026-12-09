# SPDX-FileCopyrightText: 2022-2025 Espressif Systems (Shanghai) CO LTD
# SPDX-License-Identifier: CC0-1.0
import hashlib
import logging
from collections.abc import Callable

import pytest
from pytest_embedded_idf.dut import IdfDut
from pytest_embedded_idf.utils import idf_parametrize
from pytest_embedded_qemu.app import QemuApp
from pytest_embedded_qemu.dut import QemuDut


@pytest.mark.generic
@idf_parametrize('target', ['supported_targets', 'preview_targets'], indirect=['target'])
def test_toph_belt(dut: IdfDut, log_minimum_free_heap_size: Callable[..., None]) -> None:
    """Confirm hardware builds reach the application-ready log message."""
    dut.expect('Lidar active:')
    log_minimum_free_heap_size()


@pytest.mark.host_test
@idf_parametrize('target', ['linux'], indirect=['target'])
def test_toph_belt_linux(dut: IdfDut) -> None:
    """Confirm the Linux host target reaches the application-ready message."""
    dut.expect('Lidar active:')


@pytest.mark.host_test
@pytest.mark.macos
@idf_parametrize('target', ['linux'], indirect=['target'])
def test_toph_belt_macos(dut: IdfDut) -> None:
    """Confirm the macOS-marked Linux host configuration starts successfully."""
    dut.expect('Lidar active:')


def verify_elf_sha256_embedding(app: QemuApp, sha256_reported: str) -> None:
    """Raise an error unless the reported ELF hash has the expected prefix."""
    sha256 = hashlib.sha256()
    with open(app.elf_file, 'rb') as f:
        sha256.update(f.read())
    sha256_expected = sha256.hexdigest()

    logging.info(f'ELF file SHA256: {sha256_expected}')
    logging.info(f'ELF file SHA256 (reported by the app): {sha256_reported}')

    # the app reports only the first several hex characters of the SHA256, check that they match
    if not sha256_expected.startswith(sha256_reported):
        raise ValueError('ELF file SHA256 mismatch')


@pytest.mark.qemu
@idf_parametrize('target', ['esp32', 'esp32c3'], indirect=['target'])
def test_toph_belt_host(app: QemuApp, dut: QemuDut) -> None:
    """Validate the QEMU image identity and application startup output."""
    sha256_reported = dut.expect(r'ELF file SHA256:\s+([a-f0-9]+)').group(1).decode('utf-8')
    verify_elf_sha256_embedding(app, sha256_reported)

    dut.expect('Lidar active:')
