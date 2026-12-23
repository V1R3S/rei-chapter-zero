// The one source for the map and the light. tools/level-check/check.mjs tests these numbers,
// and `node tools/level-check/check.mjs --json` prints them for Unity.
// If you change a number here, run the check, then update docs/game-design.md.
// Units are metres. x = right, y = up, z = forward (towards the giant).
export const HERO = { height: 1.0, radius: 0.35, run: 6.0, accel: 0.12, jumpH: 1.8, tUp: 0.40, fallMul: 1.5,
  glideFall: 1.6, glideFwd: 8.0, dashDist: 7.0, dashTime: 0.2, dashCool: 0.8, liftSpeed: 7.0 };
HERO.gUp = 2 * HERO.jumpH / HERO.tUp ** 2;
HERO.v0 = HERO.gUp * HERO.tUp;
HERO.gDown = HERO.gUp * HERO.fallMul;
HERO.tDown = Math.sqrt(2 * HERO.jumpH / HERO.gDown);
HERO.airTime = HERO.tUp + HERO.tDown;
HERO.jumpDist = HERO.airTime * HERO.run;

export const LAMP = { x: 0, y: 36, z: 128 };
export const SPOT = { grace: 0.5 };

// covers: boxes that block the light. h is the height above ground, y0 the ground height they stand on.
export const COVERS = [
  { id: 'gate', x: 0,   z: 2.6, w: 7, d: 0.8, h: 3.2, y0: 0 },
  { id: 'H1', x: -5,  z: 12,  w: 6.5, d: 5, h: 5.0, y0: 0, house: 1 },
  { id: 'H2', x: 5.5, z: 22,  w: 6,   d: 5, h: 5.5, y0: 0, house: 1 },
  { id: 'H3', x: -10, z: 27,  w: 6,   d: 5, h: 4.5, y0: 0, house: 1 },
  { id: 'H4', x: 15,  z: 13,  w: 5.5, d: 5, h: 4.8, y0: 0, house: 1 },
  { id: 'wallA', x: 9.5, z: 31.2, w: 5, d: 0.8, h: 2.4, y0: 0 },
  { id: 'wallB', x: 19, z: 37, w: 4, d: 0.8, h: 2.2, y0: 5 },
  { id: 'wallC', x: 10.5, z: 42.2, w: 4, d: 0.8, h: 2.2, y0: 9 },
  { id: 'rockI', x: -3, z: 90.5, w: 5, d: 2.5, h: 3.4, y0: 1 },
  { id: 'H5', x: 6, z: 97, w: 5.5, d: 5, h: 5.2, y0: 1, house: 1 },
  { id: 'tower', x: -6, z: 102, w: 6, d: 6, h: 14, y0: 1, house: 1 },
  { id: 'H6', x: 9.5, z: 106.5, w: 5, d: 4.5, h: 5, y0: 1, house: 1 },
  { id: 'arch', x: 1.5, z: 111, w: 5, d: 4, h: 4.2, y0: 1, roof: 1 },
];
// H7 and H8 stand on the sides so that the valley has 8 lit houses.
export const EXTRA_HOUSES = [{ id: 'H7', x: -17, z: 40, h: 4.6, y0: 1 }, { id: 'H8', x: -15.5, z: 95, h: 4.6, y0: 1 }];

// The small empty hut of the first four seconds. The light looks at it once and its window dies.
// It is not a hiding place and it is not one of the eight houses. It must not stand in the shadow of a house.
export const HUT = { x: -11, z: 6, w: 2.4, d: 2.4, h: 2.2, y0: 0 };
// Run 3: when the hero passes z 108 the light goes here and stays. r is the half width in metres.
export const BRIDGE = { look: [1.7, 0, 116.6], r: 4.5, fromZ: 108, gap: [113, 121], pillars: [114.2, 119.6], quietFromZ: 121,
  // the giant's side of the gap is a wall with one opening at the end of the bridge, so nobody glides around the light
  wall: { z: 121, h: 12, openFromX: -1.8, openToX: 5.2 } };

export const PRIZES = [
  { n: 1, x: 15, y: 12, z: 45.5 }, { n: 2, x: -6, y: 15, z: 102 }, { n: 3, x: 2.5, y: 10, z: 126 }];
export const LIFTS = [
  { n: 1, x: -1.2, z: 14, r: 2.5, top: 10 }, { n: 2, x: 6, z: 27.5, r: 2.5, top: 17 }];

// routes: list of [x, y, z, how, where-to-hide]
export const RUN1 = [
  [0, 0, 1.2, 'start', 'gate'],
  [-5, 0, 8.6, 'run', 'H1'],
  [5.5, 0, 18.6, 'run', 'H2'],
  [9.5, 0, 30, 'run', 'wallA'],
  [19, 5, 35.8, 'run', 'wallB'],
  [10.5, 9, 41, 'run', 'wallC'],
  [15, 12, 45.5, 'run', null]];
export const ISLAND2 = [
  [-3, 1, 88.2, 'start', 'rockI'],
  [6, 1, 93.6, 'run', 'H5'],
  [-6, 1, 98.0, 'run', 'tower']];
export const ISLAND3 = [
  [-3, 1, 88.2, 'start', 'rockI'],
  [6, 1, 93.6, 'run', 'H5'],
  [9.5, 1, 103.4, 'run', 'H6'],
  [1.5, 1, 109.4, 'run', 'arch']];

// The light looks from point to point, like a head: move (eased), hold, move. One list per section of the valley.
// It is a real cone from the lamp through the look point, r metres wide (half) at that point.
// Each entry: [x, y, z, seconds it holds there]
export const LOOK = {
  A: { name: 'village', r: 4.0, move: 14, pts: [[-6.7, 0, 7, 0.5], [-12.3, 0, 23.7, 0.3], [-3, 0, 18, 0.8], [14.7, 0, 17, 0.5]] },
  B: { name: 'hill', r: 4.0, move: 14, pts: [[7.7, 0, 25.8, 0.5], [13, 2.5, 32, 0.7], [16.7, 7, 37.2, 0.5], [1, 0, 32.5, 0.3]] },
  C: { name: 'river', r: 5.0, move: 16, pts: [[9, 0, 56, 0.6], [2, 0, 70, 0.6], [-9, 0, 84, 0.6], [10, 0, 80, 0.3]] },
  D: { name: 'island', r: 4.5, move: 14, pts: [[1.5, 1, 90, 0.7], [-1, 1, 96, 0.7], [-12, 1, 93, 0.3], [11, 1, 99.5, 0.6]] },
  E: { name: 'bridge', r: 4.5, move: 15, pts: [[1, 1, 101, 0.7], [11.5, 1, 100.5, 0.7], [6, 1, 107.5, 0.8], [-3, 1, 109, 0.3]] },
};
