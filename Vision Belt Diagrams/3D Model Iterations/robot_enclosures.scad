/*
  Five-piece enclosure — all dimensions in millimetres.

  Piece 1 internal wall-to-wall clearance: 67.5 x 51.5 mm
  Piece 1 outer footprint:                 70.0 x 54.0 mm
  Piece 4 lower base slides inside Piece 1 with 0.10 mm clearance per side.

  Parts: "piece1_base", "piece2_i_insert", "piece3_pin_plate",
         "piece4_lidar_cover", "piece5_t_lock", "assembly"
*/

part = "assembly";
$fn = 28;

// Shared enclosure dimensions.
OX = 70;
OY = 54;              // Piece 1 widened by 1 mm on this (shorter) side
WALL = 1.25;
IX = 67.5;
IY = 51.5;

// Heights.
P1_H = 26;          // Piece 1 body, without feet; walls raised by 14 mm
P2_P = 10;
P3_P = 20;
P1_FLOOR = 1.25;
P1_LEG_H = 6;
P3_T = 1.25;
P2_T = P3_T;        // Piece 2 body matches Piece 3 thickness
P2_LEG_H = 2.5;
P4_H = 30;
P4_ROOF = 1.25;
P4_BASE_H = 10;     // lower section of Piece 4 that slides into Piece 1
// Piece 4's lower section is 0.3 mm larger overall than before, leaving a
// tight 0.10 mm sliding gap per side inside Piece 1.
// This must be smaller than Piece 1's 67.5 x 51.5 mm inner clearance.
P4_SLIDE_CLEAR = 0.10;
P4_BASE_X = IX-2*P4_SLIDE_CLEAR;
P4_BASE_Y = IY-2*P4_SLIDE_CLEAR;
P4_BASE_OFS = [(OX-P4_BASE_X)/2,(OY-P4_BASE_Y)/2];
TOWER_IN = 26.5;    // 1 mm larger in both directions for the LiDAR PCB
TOWER_WALL = 1.5;   // total wall thickness; inside clearance is unchanged
TOWER_O = TOWER_IN + 2*TOWER_WALL;
TOWER_OFS = [(OX-TOWER_O)/2,(OY-TOWER_O)/2];
TOWER_BOTTOM_OPEN = TOWER_IN; // bottom tower opening matches its inside size
ROOF_T_PARALLEL_W = 6.5;       // two 6.5 mm roof cuts parallel to Piece 5
WIRE_SLOT_H = 5;               // clearance removed upward from tower base
P3_SEAT_Z = 11.5;   // internal shelf height in Piece 4

// Piece 5 T-lock and its slot in the front LiDAR-tower wall. The lock body is
// nominally 17.5 x 2 mm; the socket adds 0.2 mm clearance on every side.
T_BODY_W = 17.5;
T_BODY_H = 2;
T_SLOT_CLEAR = 0.2;
T_SLOT_W = T_BODY_W+2*T_SLOT_CLEAR;
T_SLOT_H = T_BODY_H+2*T_SLOT_CLEAR;
T_SLOT_X = TOWER_OFS[0]+(TOWER_O-T_SLOT_W)/2;
// Rear guide hole is 0.25 mm smaller overall than the front entry hole.
// This leaves only 0.075 mm clearance per side around the 17.5 x 2 mm T body.
T_REAR_SLOT_W = T_SLOT_W-0.25;
T_REAR_SLOT_H = T_SLOT_H-0.25;
T_REAR_SLOT_X = T_SLOT_X+(T_SLOT_W-T_REAR_SLOT_W)/2;
T_BODY_X = T_SLOT_X+T_SLOT_CLEAR;
T_SLOT_Z = P4_H-P4_ROOF-5.1; // center: 5.1 mm below the inside tower roof
T_BODY_LEN = TOWER_IN+TOWER_WALL-0.6+3; // extends 3 mm farther through rear guide
T_HEAD_W = T_BODY_W+2;
T_HEAD_D = 1.6;
T_HEAD_H = 3.5;

// Piece 1 connector opening and corner-only long-edge wall lengths.
// User-facing orientation: the USB/charging wall is the lower short edge
// (x=0); the 67.5 mm long direction runs from that edge toward x=OX.
BOTTOM_OPEN_W = 12.5;
BOTTOM_OPEN_Y = (OY-BOTTOM_OPEN_W)/2;
LEFT_TOP_WALL = 15;
LEFT_BOTTOM_WALL = 6;
RIGHT_TOP_WALL = 10;
RIGHT_BOTTOM_WALL = 20;

// Board dimensions.
MOS_X = 65.6;
MOS_Y = 50.3;
ESP_X = 51.8;
ESP_Y = 28.2;
LIDAR = 25.4;

MOS_1 = [(OX-MOS_X)/2,(OY-MOS_Y)/2];

// Piece 2 and Piece 3 keep their existing physical 66.5 x 49.5 mm size.
// The newly widened millimetre is only for Piece 1 and Piece 4.
I_X = IX-1;         // 66.5 mm long
I_Y = 49.5;         // unchanged 49.5 mm wide
I_OFFSET = [(OX-I_X)/2,(OY-I_Y)/2];
I_STEM_W = 27.5;    // central upright of the capital I
I_BAR_T = 8;

// ESP32 hole pattern in Piece 3. It is centred on the plate, and the two rows
// remain exactly 25.5 mm apart.
ESP_3 = [I_OFFSET[0]+(I_X-ESP_X)/2,I_OFFSET[1]+(I_Y-ESP_Y)/2];
ESP_HOLE_D = 4.25;
LIDAR_O = [(OX-LIDAR)/2,(OY-LIDAR)/2];

module rounded_box(x,y,z,r=2.5) {
  hull() for (xx=[r,x-r]) for (yy=[r,y-r])
    translate([xx,yy,0]) cylinder(r=r,h=z);
}

module p1_outer_feet() {
  // Feet overlap the whole floor thickness, creating a solid, smooth join to
  // the main body rather than a shallow interface at the underside.
  for (x=[0,OX-6]) for (y=[0,OY-6])
    translate([x,y,-P1_LEG_H]) rounded_box(6,6,P1_LEG_H+P1_FLOOR+0.15,1.2);
}

module p1_walls() {
  // Four corner-only sections on the long 67.5 mm edges. With the USB wall
  // facing downward, y=0 is the left side and y=OY is the right side. This
  // matches Piece 2: its missing I-leg is at the lower-left corner (x=0,y=0).
  // Upper-left: 15 mm downward from the upper-left corner.
  translate([OX-LEFT_TOP_WALL,0,P1_FLOOR])
    cube([LEFT_TOP_WALL,WALL,P1_H-P1_FLOOR]);
  // Lower-left: 6 mm upward from the lower-left corner.
  translate([0,0,P1_FLOOR])
    cube([LEFT_BOTTOM_WALL,WALL,P1_H-P1_FLOOR]);
  // Upper-right: 10 mm downward from the upper-right corner.
  translate([OX-RIGHT_TOP_WALL,OY-WALL,P1_FLOOR])
    cube([RIGHT_TOP_WALL,WALL,P1_H-P1_FLOOR]);
  // Lower-right: 20 mm upward from the lower-right corner.
  translate([0,OY-WALL,P1_FLOOR])
    cube([RIGHT_BOTTOM_WALL,WALL,P1_H-P1_FLOOR]);

  // Centered 12.5 mm-wide charging/USB opening in the lower short wall.
  translate([0,0,P1_FLOOR]) cube([WALL,BOTTOM_OPEN_Y,P1_H-P1_FLOOR]);
  translate([0,BOTTOM_OPEN_Y+BOTTOM_OPEN_W,P1_FLOOR])
    cube([WALL,OY-(BOTTOM_OPEN_Y+BOTTOM_OPEN_W),P1_H-P1_FLOOR]);

  // The entire upper short wall is continuous: it has no opening.
  translate([OX-WALL,0,P1_FLOOR]) cube([WALL,OY,P1_H-P1_FLOOR]);
}

// Piece 1: lower tray. Interior is exactly 67.5 x 51.5 mm wall-to-wall.
module piece1_base() {
  render(convexity=10) union() {
    p1_outer_feet();
    rounded_box(OX,OY,P1_FLOOR);
    p1_walls();
  }
}

// The four 2.5 mm legs sit beneath the remaining I material. The foot diagonal
// to the removed lower-left foot is moved 10 mm toward the center.
module i_legs() {
  stem_y0=(I_Y-I_STEM_W)/2;
  for (p=[
    [I_X-I_BAR_T/2,4],
    [I_BAR_T/2,I_Y-4],
    [I_X-I_BAR_T/2,I_Y-4-10],
    [I_BAR_T/2,stem_y0+2]
  ])
    translate([p[0]-2,p[1]-2,-P2_LEG_H]) cube([4,4,P2_LEG_H+0.15]);
}

// Piece 2: uppercase I platform. Its lower-left flange corner is removed.
// The central 27.5 mm body remains unchanged; the leg ends are trimmed to fit
// the 51.5 mm Piece 1 inner width.
module piece2_i_insert() {
  stem_y0=(I_Y-I_STEM_W)/2;
  render(convexity=10) difference() {
    union() {
      cube([I_BAR_T+0.1,I_Y,P2_T]);
      translate([I_BAR_T-0.1,stem_y0,0]) cube([I_X-2*I_BAR_T+0.2,I_STEM_W,P2_T]);
      translate([I_X-I_BAR_T-0.1,0,0]) cube([I_BAR_T+0.1,I_Y,P2_T]);
      i_legs();
    }
    // Cut the lower-left leg/flange away.
    translate([-0.1,-0.1,-0.1])
      cube([I_BAR_T+0.2,stem_y0+0.1,P2_T+0.2]);
  }
}

// All 30 ESP32 wire holes go through the wall-free Piece 3. Holes are 4.25 mm
// diameter and rows are 25.5 mm apart, as measured from the ESP32 pins.
module esp_pin_holes() {
  row_y=[ESP_3[1]+(ESP_Y-25.5)/2,ESP_3[1]+(ESP_Y+25.5)/2];
  for (y=row_y) for (i=[-7:7])
    translate([ESP_3[0]+ESP_X/2+i*2.54,y,-0.1])
      cylinder(d=ESP_HOLE_D,h=P3_T+0.2);
}

// Piece 3: plain, wall-free plate, 66.5 x 49.5 mm with unobstructed ESP32 holes.
module piece3_pin_plate() {
  difference() {
    translate([I_OFFSET[0],I_OFFSET[1],0]) rounded_box(I_X,I_Y,P3_T,1.8);
    esp_pin_holes();
  }
}

// Tapered roof opening: 22 mm at the outside, narrowing to 14 mm inside.
// From the exterior, the four faces slope down and inward toward the sensor.
module tapered_sensor_opening() {
  z0=P4_H-P4_ROOF-0.1;
  z1=P4_H+0.1;
  polyhedron(
    points=[
      [OX/2-7,OY/2-7,z0],[OX/2+7,OY/2-7,z0],
      [OX/2+7,OY/2+7,z0],[OX/2-7,OY/2+7,z0],
      [OX/2-11,OY/2-11,z1],[OX/2+11,OY/2-11,z1],
      [OX/2+11,OY/2+11,z1],[OX/2-11,OY/2+11,z1]
    ],
    faces=[[0,3,2,1],[4,5,6,7],[0,1,5,4],[1,2,6,5],
           [2,3,7,6],[3,0,4,7]]
  );
}

// Two 6.5 mm-wide cuts begin at the INNER edge of the tapered sensor opening,
// then run side-to-side all the way to the tower walls. Their long direction
// is parallel to the long direction of Piece 5's T-slot openings.
module p4_roof_t_parallel_openings() {
  roof_z=P4_H-P4_ROOF-0.1;
  // The tapered square is 14 mm wide at the inside/underside of the roof.
  // Slight overlap avoids a paper-thin divider between each cut and it.
  sensor_x0=OX/2-7;
  sensor_x1=OX/2+7;
  roof_y=OY/2-ROOF_T_PARALLEL_W/2;
  translate([TOWER_OFS[0]-0.1,roof_y,roof_z])
    cube([sensor_x0-TOWER_OFS[0]+0.2,ROOF_T_PARALLEL_W,P4_ROOF+0.2]);
  translate([sensor_x1-0.1,roof_y,roof_z])
    cube([TOWER_OFS[0]+TOWER_O-sensor_x1+0.2,ROOF_T_PARALLEL_W,
          P4_ROOF+0.2]);
}

// Compact lower ring with 0.10 mm clearance on all four sides inside Piece 1.
module p4_lower_ring() {
  difference() {
    translate([P4_BASE_OFS[0],P4_BASE_OFS[1],0])
      rounded_box(P4_BASE_X,P4_BASE_Y,P4_BASE_H);
    translate([P4_BASE_OFS[0]+WALL,P4_BASE_OFS[1]+WALL,-0.1])
      cube([P4_BASE_X-2*WALL,P4_BASE_Y-2*WALL,P4_BASE_H+0.2]);
  }
}

// Thirty square wire passages remain centred on Piece 3's two ESP32 pin rows:
// 15 at each tower-base side. Their existing openings continue completely
// through the thicker tower walls, from the base up 5 mm, rather than being
// narrowed by the added wall thickness.
module p4_esp_wire_passages() {
  row_y=[ESP_3[1]+(ESP_Y-25.5)/2,ESP_3[1]+(ESP_Y+25.5)/2];
  deck_z=P4_BASE_H-P4_ROOF-0.1;
  passage_h=P4_BASE_H+WIRE_SLOT_H-deck_z+0.1;
  for (y=row_y) for (i=[-7:7]) {
    x=ESP_3[0]+ESP_X/2+i*2.54;
    y0=y-ESP_HOLE_D/2;
    y1=y+ESP_HOLE_D/2;
    translate([x-ESP_HOLE_D/2,y0,deck_z])
      cube([ESP_HOLE_D,ESP_HOLE_D,passage_h]);
    // Remove only the newly added outer-wall material needed to keep this
    // same wire opening fully open from the exterior.
    if (y < OY/2)
      translate([x-ESP_HOLE_D/2,TOWER_OFS[1]-0.1,deck_z])
        cube([ESP_HOLE_D,y0-TOWER_OFS[1]+0.2,passage_h]);
    else
      translate([x-ESP_HOLE_D/2,y1-0.1,deck_z])
        cube([ESP_HOLE_D,TOWER_OFS[1]+TOWER_O-y1+0.2,passage_h]);
  }
}

// A connected deck at the 10 mm level changes the compact lower section into
// the centred tower. Its opening exactly matches the tower's 26.5 mm space.
module p4_transition_deck() {
  difference() {
    translate([P4_BASE_OFS[0],P4_BASE_OFS[1],P4_BASE_H-P4_ROOF])
      rounded_box(P4_BASE_X,P4_BASE_Y,P4_ROOF);
    translate([OX/2-TOWER_BOTTOM_OPEN/2,OY/2-TOWER_BOTTOM_OPEN/2,
               P4_BASE_H-P4_ROOF-0.1])
      cube([TOWER_BOTTOM_OPEN,TOWER_BOTTOM_OPEN,P4_ROOF+0.2]);
    p4_esp_wire_passages();
  }
}

// The centered upper tower keeps its 26.5 mm inside clearance around the
// 25.4 mm LiDAR PCB. Its 1.5 mm walls leave the inside size unchanged.
module p4_lidar_tower() {
  tower_h=P4_H-P4_BASE_H+0.1;
  translate([TOWER_OFS[0],TOWER_OFS[1],P4_BASE_H-0.1])
    difference() {
      rounded_box(TOWER_O,TOWER_O,tower_h,1.8);
      translate([TOWER_WALL,TOWER_WALL,-0.1])
        cube([TOWER_O-2*TOWER_WALL,TOWER_O-2*TOWER_WALL,
              tower_h-P4_ROOF+0.2]);
    }
}

// The front slot receives Piece 5's full-width 17.5 x 2 mm body. The added
// print clearance makes the actual socket 17.9 x 2.4 mm.
module t_lock_slot() {
  translate([T_SLOT_X,TOWER_OFS[1]-0.1,T_SLOT_Z-T_SLOT_H/2])
    cube([T_SLOT_W,TOWER_WALL+0.2,T_SLOT_H]);
}

// The rear wall receives the same T body through a smaller, tightly fitting
// guide hole. Its center exactly matches the front entry slot.
module t_lock_rear_guide_hole() {
  translate([T_REAR_SLOT_X,TOWER_OFS[1]+TOWER_O-TOWER_WALL-0.1,
             T_SLOT_Z-T_REAR_SLOT_H/2])
    cube([T_REAR_SLOT_W,TOWER_WALL+0.2,T_REAR_SLOT_H]);
}

// Piece 5: removable T-shaped lock. Its full 17.5 x 2 mm body crosses the
// tower, continues through the tight rear guide hole, and secures the LiDAR.
module piece5_t_lock() {
  union() {
    // Full-width body slides through both aligned tower-wall holes.
    cube([T_BODY_W,T_BODY_LEN,T_BODY_H]);
    // Exterior head prevents the lock from sliding completely into Piece 4.
    translate([(T_BODY_W-T_HEAD_W)/2,-T_HEAD_D+0.2,(T_BODY_H-T_HEAD_H)/2])
      cube([T_HEAD_W,T_HEAD_D,T_HEAD_H]);
  }
}

// Piece 4: 30 mm total height. Its compact lower section slides inside Piece 1,
// then becomes the centred LiDAR tower with a Piece 5 slot.
module piece4_lidar_cover() {
  render(convexity=10) difference() {
    union() {
      p4_lower_ring();
      p4_transition_deck();
      p4_lidar_tower();
    }
    tapered_sensor_opening();
    p4_roof_t_parallel_openings();
    p4_esp_wire_passages();
    t_lock_slot();
    t_lock_rear_guide_hole();
  }
}

module assembly() {
  color("gainsboro") piece1_base();
  translate([I_OFFSET[0],I_OFFSET[1],P2_P]) color("slategray") piece2_i_insert();
  translate([0,0,P3_P]) color("royalblue") piece3_pin_plate();
  translate([0,0,P1_H]) color("tomato",0.5) piece4_lidar_cover();
  translate([T_BODY_X,TOWER_OFS[1],P1_H+T_SLOT_Z-T_BODY_H/2])
    color("gold") piece5_t_lock();
}

if (part=="piece1_base") piece1_base();
else if (part=="piece2_i_insert") piece2_i_insert();
else if (part=="piece3_pin_plate") piece3_pin_plate();
else if (part=="piece4_lidar_cover") piece4_lidar_cover();
else if (part=="piece5_t_lock") piece5_t_lock();
else assembly();
