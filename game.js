import * as THREE from "three";

const WALL_H = 2.7;
const EYE = 1.62;
const RADIUS = 0.34;

const hud = {
  objective: document.getElementById("objective"),
  location: document.getElementById("location"),
  battery: document.getElementById("battery"),
  note: document.getElementById("note"),
  prompt: document.getElementById("prompt"),
  menu: document.getElementById("menu"),
  menuKicker: document.getElementById("menu-kicker"),
  menuLead: document.getElementById("menu-lead"),
  menuPlay: document.getElementById("play"),
  ending: document.getElementById("ending"),
  endingKicker: document.getElementById("ending-kicker"),
  endingTitle: document.getElementById("ending-title"),
  endingLead: document.getElementById("ending-lead"),
  prologue: document.getElementById("prologue"),
  proText: document.getElementById("pro-text"),
  proNext: document.getElementById("pro-next"),
  flash: document.getElementById("flash"),
  boot: document.getElementById("boot-error"),
};

const renderer = new THREE.WebGLRenderer({ antialias: false, alpha: false, powerPreference: "high-performance" });
renderer.setPixelRatio(1);
renderer.outputColorSpace = THREE.SRGBColorSpace;
renderer.toneMapping = THREE.NoToneMapping;
renderer.setClearColor(0x050403, 1);
renderer.domElement.id = "view";
document.body.prepend(renderer.domElement);

const scene = new THREE.Scene();
scene.background = new THREE.Color(0x050403);
scene.fog = new THREE.FogExp2(0x070605, 0.015);

const camera = new THREE.PerspectiveCamera(72, 1, 0.08, 40);
camera.rotation.order = "YXZ";
scene.add(camera);

const spotTarget = new THREE.Object3D();
scene.add(spotTarget);
const spot = new THREE.SpotLight(0xffe2c4, 0, 17, 0.48, 0.5, 1.4);
spot.target = spotTarget;
camera.add(spot);

scene.add(new THREE.AmbientLight(0x4a4038, 0.7));

const player = { x: 4, z: 6 };
let yaw = -Math.PI / 2;
let pitch = 0;
let battery = 100;
let lightOn = true;
let hasKey = false;
let hasLever = false;
let hasChain = false;
let hasShard = false;
let won = false;
let started = false;
let locked = false;
let bob = 0;
let shake = 0;
let flash = 0;
let stepTimer = 0;
let heartTimer = 0;
let doorAngle = 0;
let viewY = 0;
let lastRoom = "";
let locTimer = 0;
let hallIntro = false;

const keys = {};
const colliders = [];
const solids = [];
const floors = [];
const items = [];

let audioCtx = null;
let master = null;
let noiseBuf = null;

const clock = new THREE.Clock();

function ps1(mat) {
  mat.onBeforeCompile = (shader) => {
    shader.vertexShader = shader.vertexShader.replace(
      "#include <project_vertex>",
      /* glsl */ `
        vec4 mvPosition = vec4(transformed, 1.0);
        mvPosition = modelViewMatrix * mvPosition;
        gl_Position = projectionMatrix * mvPosition;
        gl_Position.xyz /= gl_Position.w;
        gl_Position.xy = floor(gl_Position.xy * 200.0) / 200.0;
        gl_Position.xyz *= gl_Position.w;
      `
    );
  };
}

function makeTexture(paint) {
  const canvas = document.createElement("canvas");
  canvas.width = 64;
  canvas.height = 64;
  const g = canvas.getContext("2d");
  paint(g);
  const img = g.getImageData(0, 0, 64, 64);
  const d = img.data;
  for (let i = 0; i < d.length; i += 4) {
    d[i] &= 0xe0;
    d[i + 1] &= 0xe0;
    d[i + 2] &= 0xe0;
  }
  g.putImageData(img, 0, 0);
  const tex = new THREE.CanvasTexture(canvas);
  tex.magFilter = THREE.NearestFilter;
  tex.minFilter = THREE.NearestFilter;
  tex.wrapS = THREE.RepeatWrapping;
  tex.wrapT = THREE.RepeatWrapping;
  tex.colorSpace = THREE.SRGBColorSpace;
  return tex;
}

function noise(g, color, count, alpha) {
  g.fillStyle = color;
  for (let i = 0; i < count; i++) {
    g.globalAlpha = alpha * (0.4 + Math.random());
    g.fillRect(Math.random() * 64, Math.random() * 64, 1 + Math.random() * 3, 1 + Math.random() * 3);
  }
  g.globalAlpha = 1;
}

const textures = {
  plaster: makeTexture((g) => {
    g.fillStyle = "#4a3834";
    g.fillRect(0, 0, 64, 64);
    g.fillStyle = "#3a2c2a";
    for (let x = 0; x < 64; x += 16) g.fillRect(x, 0, 2, 64);
    g.fillStyle = "#2a2420";
    g.fillRect(8, 20, 18, 10);
    g.fillStyle = "#243028";
    g.fillRect(40, 40, 14, 9);
    noise(g, "#1a1210", 40, 0.45);
  }),
  wood: makeTexture((g) => {
    g.fillStyle = "#2c2218";
    g.fillRect(0, 0, 64, 64);
    for (let y = 0; y < 64; y += 8) {
      g.fillStyle = y % 16 === 0 ? "#3a2c20" : "#241910";
      g.fillRect(0, y, 64, 7);
      g.fillStyle = "#120e0a";
      g.fillRect(0, y + 7, 64, 1);
    }
    noise(g, "#0c0a08", 30, 0.4);
  }),
  tile: makeTexture((g) => {
    g.fillStyle = "#1c2422";
    g.fillRect(0, 0, 64, 64);
    g.fillStyle = "#2a3432";
    for (let y = 0; y < 64; y += 16) {
      for (let x = 0; x < 64; x += 16) g.fillRect(x, y, 15, 15);
    }
    g.fillStyle = "#3a2a22";
    g.fillRect(4, 36, 10, 8);
    noise(g, "#0a0c0c", 24, 0.5);
  }),
  concrete: makeTexture((g) => {
    g.fillStyle = "#2a2928";
    g.fillRect(0, 0, 64, 64);
    noise(g, "#121110", 80, 0.55);
    noise(g, "#3a3834", 30, 0.35);
    g.fillStyle = "#1a1412";
    g.fillRect(0, 30, 64, 3);
  }),
  dirt: makeTexture((g) => {
    g.fillStyle = "#1a1c12";
    g.fillRect(0, 0, 64, 64);
    noise(g, "#101208", 70, 0.7);
    noise(g, "#2a2414", 40, 0.45);
    g.fillStyle = "#24301a";
    g.fillRect(20, 10, 6, 14);
  }),
  thicket: makeTexture((g) => {
    g.fillStyle = "#0c100c";
    g.fillRect(0, 0, 64, 64);
    g.fillStyle = "#1a140e";
    for (let x = 2; x < 64; x += 7) g.fillRect(x, 0, 3, 64);
    noise(g, "#060804", 50, 0.6);
  }),
  paper: makeTexture((g) => {
    g.fillStyle = "#c2b498";
    g.fillRect(0, 0, 64, 64);
    g.fillStyle = "#2a241c";
    for (let y = 8; y < 60; y += 6) g.fillRect(6, y, 40 + (y % 12), 1);
  }),
};

function mapped(name, rx, ry, tint = 0xffffff) {
  const map = textures[name].clone();
  map.needsUpdate = true;
  map.wrapS = THREE.RepeatWrapping;
  map.wrapT = THREE.RepeatWrapping;
  map.magFilter = THREE.NearestFilter;
  map.minFilter = THREE.NearestFilter;
  map.colorSpace = THREE.SRGBColorSpace;
  map.repeat.set(rx, ry);
  const mat = new THREE.MeshLambertMaterial({ map, color: tint, side: THREE.DoubleSide });
  ps1(mat);
  return mat;
}

function cut(a, b, gaps) {
  const list = gaps
    .map((g) => [Math.max(a, Math.min(b, g.from)), Math.max(a, Math.min(b, g.to))])
    .filter((g) => g[1] - g[0] > 0.02)
    .sort((p, q) => p[0] - q[0]);
  const segs = [];
  let c = a;
  for (const [g0, g1] of list) {
    if (g0 > c + 0.02) segs.push([c, g0]);
    c = Math.max(c, g1);
  }
  if (b - c > 0.02) segs.push([c, b]);
  return segs;
}

function addWall(x1, z1, x2, z2, y, matName, h = WALL_H, tint = 0xffffff, solid = true) {
  if (Math.abs(z1 - z2) < 1e-4 && x1 > x2) [x1, x2] = [x2, x1];
  if (Math.abs(x1 - x2) < 1e-4 && z1 > z2) [z1, z2] = [z2, z1];
  const dx = x2 - x1;
  const dz = z2 - z1;
  const len = Math.hypot(dx, dz);
  if (len < 0.04) return;
  if (solid) colliders.push({ x1, z1, x2, z2 });
  const mesh = new THREE.Mesh(new THREE.BoxGeometry(len, h, 0.16), mapped(matName, len / 1.5, h / 1.5, tint));
  mesh.position.set((x1 + x2) / 2, y + h / 2, (z1 + z2) / 2);
  mesh.quaternion.setFromUnitVectors(new THREE.Vector3(1, 0, 0), new THREE.Vector3(dx / len, 0, dz / len));
  scene.add(mesh);
}

function subtractRect(rect, hole) {
  const x1 = rect.x;
  const z1 = rect.z;
  const x2 = rect.x + rect.w;
  const z2 = rect.z + rect.d;
  const hx1 = Math.max(x1, hole.x);
  const hz1 = Math.max(z1, hole.z);
  const hx2 = Math.min(x2, hole.x + hole.w);
  const hz2 = Math.min(z2, hole.z + hole.d);
  if (hx2 - hx1 < 0.02 || hz2 - hz1 < 0.02) return [rect];
  const pieces = [];
  if (hz1 - z1 > 0.02) pieces.push({ x: x1, z: z1, w: x2 - x1, d: hz1 - z1 });
  if (z2 - hz2 > 0.02) pieces.push({ x: x1, z: hz2, w: x2 - x1, d: z2 - hz2 });
  if (hx1 - x1 > 0.02) pieces.push({ x: x1, z: hz1, w: hx1 - x1, d: hz2 - hz1 });
  if (x2 - hx2 > 0.02) pieces.push({ x: hx2, z: hz1, w: x2 - hx2, d: hz2 - hz1 });
  return pieces;
}

function addFloor(x, z, w, d, y, name, matName, holes) {
  let pieces = [{ x, z, w, d }];
  for (const hole of holes || []) {
    const next = [];
    for (const piece of pieces) next.push(...subtractRect(piece, hole));
    pieces = next;
  }
  for (const piece of pieces) {
    if (piece.w < 0.05 || piece.d < 0.05) continue;
    floors.push({ x: piece.x, z: piece.z, x2: piece.x + piece.w, z2: piece.z + piece.d, y, name });
    const mesh = new THREE.Mesh(new THREE.PlaneGeometry(piece.w, piece.d), mapped(matName, piece.w / 2, piece.d / 2));
    mesh.rotation.x = -Math.PI / 2;
    mesh.position.set(piece.x + piece.w / 2, y, piece.z + piece.d / 2);
    scene.add(mesh);
  }
}

function addCeil(x, z, w, d, y, matName, holes) {
  let pieces = [{ x, z, w, d }];
  for (const hole of holes || []) {
    const next = [];
    for (const piece of pieces) next.push(...subtractRect(piece, hole));
    pieces = next;
  }
  for (const piece of pieces) {
    const mesh = new THREE.Mesh(
      new THREE.PlaneGeometry(piece.w, piece.d),
      mapped(matName, piece.w / 2, piece.d / 2, 0x6a625c)
    );
    mesh.rotation.x = Math.PI / 2;
    mesh.position.set(piece.x + piece.w / 2, y, piece.z + piece.d / 2);
    scene.add(mesh);
  }
}

function addRoom(r) {
  const inset = 0;
  const x0 = r.x + inset;
  const x1 = r.x + r.w - inset;
  const z0 = r.z + inset;
  const z1 = r.z + r.d - inset;
  const gaps = (side) => r.gaps.filter((g) => g.side === side);
  const skip = new Set(r.skip || []);
  const h = r.wallH || WALL_H;
  const tint = r.tint || 0xffffff;
  if (!skip.has("s")) for (const [a, b] of cut(x0, x1, gaps("s"))) addWall(a, z0, b, z0, r.y, r.wall, h, tint);
  if (!skip.has("n")) for (const [a, b] of cut(x0, x1, gaps("n"))) addWall(a, z1, b, z1, r.y, r.wall, h, tint);
  if (!skip.has("w")) for (const [a, b] of cut(z0, z1, gaps("w"))) addWall(x0, a, x0, b, r.y, r.wall, h, tint);
  if (!skip.has("e")) for (const [a, b] of cut(z0, z1, gaps("e"))) addWall(x1, a, x1, b, r.y, r.wall, h, tint);
  addFloor(r.x, r.z, r.w, r.d, r.y, r.name, r.floor, r.holes);
  if (r.ceil !== false) addCeil(r.x, r.z, r.w, r.d, r.y + (r.ceilH || h), r.wall, r.ceilHoles);
}

function solidBox(w, h, d, x, bottom, z, mat, solid = true) {
  const mesh = new THREE.Mesh(new THREE.BoxGeometry(w, h, d), mat);
  mesh.position.set(x, bottom + h / 2, z);
  scene.add(mesh);
  if (solid) solids.push({ minX: x - w / 2, maxX: x + w / 2, minZ: z - d / 2, maxZ: z + d / 2 });
  return mesh;
}

function addLight(x, y, z, color, intensity, distance) {
  const light = new THREE.PointLight(color, intensity, distance, 2);
  light.position.set(x, y, z);
  scene.add(light);
  const bulb = new THREE.Mesh(
    new THREE.SphereGeometry(0.08, 5, 4),
    new THREE.MeshBasicMaterial({ color })
  );
  bulb.position.copy(light.position);
  scene.add(bulb);
  return { light, bulb };
}

function addNote(x, z, y, text, rotY) {
  const mat = mapped("paper", 1, 1);
  const mesh = new THREE.Mesh(new THREE.PlaneGeometry(0.42, 0.52), mat);
  mesh.position.set(x, y + 1.25, z);
  mesh.rotation.y = rotY;
  scene.add(mesh);
  items.push({ type: "note", x, z, text, mesh });
}

function addBattery(x, z, y) {
  const mat = new THREE.MeshLambertMaterial({ color: 0x2a3a28, emissive: 0x112211 });
  ps1(mat);
  const mesh = solidBox(0.16, 0.28, 0.1, x, y, z, mat, false);
  items.push({ type: "battery", x, z, y, mesh, taken: false });
}

const rooms = [
  { name: "Крыльцо", x: 2, z: -2, w: 4, d: 4, y: 0, floor: "wood", wall: "plaster", ceil: false, skip: ["n"], gaps: [{ side: "n", from: 3, to: 5 }] },
  { name: "Прихожая", x: 0, z: 2, w: 8, d: 8, y: 0, floor: "wood", wall: "plaster", skip: ["e"], gaps: [{ side: "s", from: 3, to: 5 }, { side: "e", from: 4, to: 7 }] },
  { name: "Коридор", x: 8, z: 0, w: 4, d: 16, y: 0, floor: "wood", wall: "plaster", skip: ["n"], gaps: [{ side: "w", from: 4, to: 7 }, { side: "e", from: 2, to: 4.5 }, { side: "e", from: 9.2, to: 11.6 }, { side: "n", from: 8.7, to: 11.3 }] },
  { name: "Спальня", x: 12, z: 0, w: 9, d: 8, y: 0, floor: "wood", wall: "plaster", skip: ["w"], gaps: [{ side: "w", from: 2, to: 4.5 }] },
  { name: "Ванная", x: 12, z: 8, w: 6, d: 7, y: 0, floor: "tile", wall: "tile", skip: ["w", "s"], gaps: [{ side: "w", from: 9.2, to: 11.6 }] },
  { name: "Кухня", x: 4, z: 16, w: 12, d: 10, y: 0, floor: "wood", wall: "plaster", holes: [{ x: 4.05, z: 21, w: 3.05, d: 5.25 }], gaps: [{ side: "s", from: 8.7, to: 11.3 }, { side: "e", from: 18.2, to: 20.8 }, { side: "n", from: 4.2, to: 6.9 }, { side: "n", from: 11, to: 14 }] },
  { name: "Кладовая", x: 16, z: 17.4, w: 6, d: 5.4, y: 0, floor: "wood", wall: "plaster", skip: ["w"], gaps: [] },
  { name: "Подвал", x: -8, z: 26.02, w: 16, d: 16, y: -3, floor: "concrete", wall: "concrete", wallH: 2.5, ceilH: 2.45, tint: 0x887878, skip: ["s"], gaps: [], ceilHoles: [{ x: 4.15, z: 26.02, w: 2.8, d: 1.4 }] },
  { name: "Чаща", x: 10, z: 26, w: 24, d: 24, y: 0, floor: "dirt", wall: "thicket", wallH: 4.4, ceil: false, tint: 0x3a3428, skip: ["s"], gaps: [] },
];

for (const room of rooms) addRoom(room);

addWall(4, 21, 4, 26, -3, "concrete", 2.98, 0x887878);
addWall(4.2, 26, 6.9, 26, 0, "plaster", 2.7, 0xffffff, false);
addWall(6.95, 21, 6.95, 26.02, -3, "concrete", 3.02, 0x887878);
addWall(-8, 26, 4.15, 26, -3, "concrete", 2.5, 0x887878);
addWall(6.95, 26, 8, 26, -3, "concrete", 2.5, 0x887878);
addWall(16, 26, 34, 26, 0, "thicket", 4.4, 0x3a3428);

const STAIR = { x0: 4.35, x1: 6.75, z0: 21, z1: 26.05, count: 8, drop: 3 };
const stepDepth = (STAIR.z1 - STAIR.z0) / STAIR.count;
const stepWidth = STAIR.x1 - STAIR.x0;
for (let i = 0; i < STAIR.count; i++) {
  const yTop = -STAIR.drop * ((i + 1) / STAIR.count);
  const height = yTop + 3.08;
  const step = new THREE.Mesh(
    new THREE.BoxGeometry(stepWidth, height, stepDepth * 0.98),
    mapped("concrete", 1.2, 1, 0x9a8a80)
  );
  step.position.set((STAIR.x0 + STAIR.x1) / 2, -3.08 + height / 2, STAIR.z0 + (i + 0.5) * stepDepth);
  scene.add(step);
}

const woodMat = mapped("wood", 1, 1, 0x8a7060);
const hatch = new THREE.Group();
for (const barY of [0.32, 0.68]) {
  const plank = new THREE.Mesh(new THREE.BoxGeometry(2.28, 0.1, 0.08), woodMat);
  plank.position.set(0, barY, 0);
  hatch.add(plank);
}
hatch.position.set(5.55, 0, 21.02);
scene.add(hatch);
const woodsGate = new THREE.Group();
for (const barY of [0.38, 0.86, 1.34]) {
  const plank = new THREE.Mesh(new THREE.BoxGeometry(2.85, 0.12, 0.08), woodMat);
  plank.position.set(0, barY, 0);
  woodsGate.add(plank);
}
woodsGate.position.set(12.5, 0, 25.96);
scene.add(woodsGate);
solidBox(1.2, 0.72, 0.48, 20.5, 0, 21.5, woodMat);
const darkMat = new THREE.MeshLambertMaterial({ color: 0x1a1412 });
ps1(darkMat);
const tileMat = mapped("tile", 1, 1);

solidBox(1.1, 0.7, 0.7, 6.3, 0, 7.6, woodMat);
solidBox(0.45, 1.3, 0.8, 11.15, 0, 1.2, darkMat);
solidBox(2.1, 0.55, 1.5, 16.7, 0, 5.4, woodMat);
solidBox(1.7, 0.55, 0.75, 15.4, 0, 13.5, tileMat);
solidBox(0.7, 1.9, 0.7, 14.7, 0, 17.7, darkMat);
solidBox(1.5, 0.72, 0.9, 9.3, 0, 21.2, woodMat);
solidBox(1.3, 0.7, 0.8, -1.4, -3, 36, darkMat);
solidBox(0.7, 0.55, 0.7, -6.2, -3, 31, darkMat);
solidBox(0.6, 0.4, 0.6, 5.4, -3, 39, darkMat);

// Closet: open toward the bedroom, figure can stand inside.
solidBox(0.12, 2.1, 1.3, 18.55, 0, 1.15, darkMat);
solidBox(0.12, 2.1, 1.3, 20.15, 0, 1.15, darkMat);
solidBox(1.7, 2.1, 0.12, 19.35, 0, 0.52, darkMat);
solidBox(1.7, 0.1, 1.3, 19.35, 2.05, 1.15, darkMat, false);

const tv = new THREE.Mesh(
  new THREE.PlaneGeometry(0.55, 0.4),
  new THREE.MeshBasicMaterial({ color: 0x031208 })
);
tv.position.set(14.6, 1.2, 0.18);
tv.rotation.y = 0;
scene.add(tv);

const mirror = new THREE.Mesh(
  new THREE.PlaneGeometry(0.8, 1.1),
  new THREE.MeshBasicMaterial({ color: 0x0c1412 })
);
mirror.position.set(17.78, 1.45, 12.2);
mirror.rotation.y = -Math.PI / 2;
scene.add(mirror);

addNote(0.16, 5.2, 0, "Не смотри в углы. Если она выйдет — не успеешь моргнуть.", Math.PI / 2);
addNote(15.82, 17.55, 0, "Рычаг от подвала лежит в кладовой. Без него вниз не спуститься.", -Math.PI / 2);
addNote(16.4, 7.82, 0, "В шкафу темно. Так и должно быть.", Math.PI);
addNote(14.4, 14.82, 0, "Осколок на полу. Смотри на неё и ударь, пока не отвернулась.", Math.PI);
addNote(-7.82, 34, -3, "На столе ключ от цепи. Парадный ключ выброшен в чащу.", Math.PI / 2);
addNote(14.7, 25.78, 0, "Чаща за этой дверью. Цепь снять нечем — ключ в подвале.", Math.PI);
addNote(22.3, 44.12, 0, "Парадный ключ на пне. Дальше дороги нет.", Math.PI);

const leverMat = new THREE.MeshLambertMaterial({ color: 0x9a9488, emissive: 0x2a2818, emissiveIntensity: 0.4 });
ps1(leverMat);
const leverMesh = solidBox(0.36, 0.1, 0.12, 20.5, 0.74, 21.5, leverMat, false);
items.push({ type: "lever", x: 20.5, z: 21.5, mesh: leverMesh, taken: false });
const shardMat = new THREE.MeshLambertMaterial({ color: 0xd8e4ea, emissive: 0x334048, emissiveIntensity: 0.7 });
ps1(shardMat);
const shardMesh = solidBox(0.16, 0.04, 0.22, 16.85, 0.02, 12.15, shardMat, false);
items.push({ type: "shard", x: 16.85, z: 12.15, mesh: shardMesh, taken: false });
addBattery(6.2, 17.6, 0.02);
addBattery(3.2, 38.2, -2.98);

const chainMat = new THREE.MeshLambertMaterial({ color: 0x8a8478, emissive: 0x2a2818, emissiveIntensity: 0.4 });
ps1(chainMat);
const chainMesh = solidBox(0.22, 0.08, 0.16, -1.4, -2.26, 35.62, chainMat, false);
items.push({ type: "chain", x: -1.4, z: 35.62, mesh: chainMesh, taken: false });
const stumpMat = mapped("wood", 1, 1, 0x4a3428);
solidBox(0.8, 0.42, 0.8, 23.2, 0, 43.85, stumpMat);
solidBox(0.12, 1.35, 0.12, 22.3, 0, 44.28, stumpMat);
solidBox(0.34, 0.2, 0.26, 21.5, 0, 42.5, darkMat);
solidBox(0.28, 0.16, 0.3, 24.7, 0, 42.9, darkMat);
solidBox(0.3, 0.18, 0.24, 24.5, 0, 45.1, darkMat);
const keyMat = new THREE.MeshLambertMaterial({ color: 0xb5924a, emissive: 0x4a3814, emissiveIntensity: 0.6 });
ps1(keyMat);
const keyMesh = solidBox(0.28, 0.06, 0.08, 23.2, 0.44, 43.32, keyMat, false);
items.push({ type: "key", x: 23.2, z: 43.32, mesh: keyMesh, taken: false });
addBattery(15.2, 36.4, 0.02);

const doorPivot = new THREE.Group();
doorPivot.position.set(3.02, 0, 2);
const doorMat = mapped("wood", 1, 2, 0x6a5040);
const door = new THREE.Mesh(new THREE.BoxGeometry(1.9, 2.35, 0.1), doorMat);
door.position.set(0.95, 1.18, 0);
doorPivot.add(door);
scene.add(doorPivot);

const foyerLight = addLight(4, 2.45, 6, 0xffc9a0, 10, 11);
const hallLight = addLight(10, 2.5, 8, 0xffd8ae, 8, 14);
const bedLight = addLight(16.2, 2.35, 4.2, 0xffaa88, 3.2, 9);
addLight(15.2, 2.35, 12, 0x8aaa88, 4.5, 9);
const kitchenLight = addLight(10, 2.4, 20.5, 0xffddaa, 7, 12);
addLight(5.55, 1.35, 23.4, 0xffc9a2, 6, 9);
addLight(5.55, -0.55, 22.4, 0xffc9a2, 5, 7);
const basementLight = addLight(0.2, -0.9, 34, 0xaa2222, 6, 14);
addLight(12.6, 2.4, 31, 0x6a7058, 7, 12);
addLight(23.2, 2.1, 43.4, 0x8a9070, 8, 11);
addLight(20, 6.5, 40, 0x8a9070, 14, 22);

const moon = new THREE.Mesh(
  new THREE.CircleGeometry(1.7, 7),
  new THREE.MeshBasicMaterial({ color: 0xc2bba6 })
);
moon.position.set(22, 11, 52);
moon.lookAt(16, 0, 30);
scene.add(moon);

function addTree(x, z) {
  const trunk = new THREE.Mesh(
    new THREE.CylinderGeometry(0.16, 0.22, 1.8, 5),
    new THREE.MeshLambertMaterial({ color: 0x1a120e })
  );
  trunk.position.set(x, 0.9, z);
  scene.add(trunk);
  const top = new THREE.Mesh(
    new THREE.ConeGeometry(0.9, 2.4, 5),
    new THREE.MeshLambertMaterial({ color: 0x10160e })
  );
  top.position.set(x, 2.5, z);
  scene.add(top);
  solids.push({ minX: x - 0.28, maxX: x + 0.28, minZ: z - 0.28, maxZ: z + 0.28 });
}

const rand = mulberry(11);
for (let i = 0; i < 34; i++) {
  const x = 11.4 + rand() * 21;
  const z = 29 + rand() * 19;
  if (x > 11.05 && x < 13.95 && z < 36.5) continue;
  const ax = 12.5;
  const az = 34.5;
  const bx = 23.2;
  const bz = 43.6;
  const pdx = bx - ax;
  const pdz = bz - az;
  const plen = pdx * pdx + pdz * pdz;
  let pt = ((x - ax) * pdx + (z - az) * pdz) / plen;
  pt = Math.max(0, Math.min(1, pt));
  if (Math.hypot(x - (ax + pt * pdx), z - (az + pt * pdz)) < 1.6) continue;
  if (Math.hypot(x - 23.2, z - 43.6) < 2.8) continue;
  addTree(x, z);
}

function mulberry(seed) {
  return function () {
    seed |= 0;
    seed = (seed + 0x6d2b79f5) | 0;
    let t = Math.imul(seed ^ (seed >>> 15), 1 | seed);
    t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  };
}

const figure = {
  mode: "gone",
  timer: 0,
  grace: 0,
  cooldown: 36,
  x: 0,
  z: 0,
  tx: 0,
  tz: 0,
  mesh: new THREE.Group(),
  head: null,
};

function buildFigure() {
  const coat = new THREE.MeshLambertMaterial({ color: 0x3a3844 });
  const pants = new THREE.MeshLambertMaterial({ color: 0x24222c });
  const skin = new THREE.MeshLambertMaterial({ color: 0xa89080 });
  const shoe = new THREE.MeshLambertMaterial({ color: 0x141414 });
  const hair = new THREE.MeshLambertMaterial({ color: 0x14120f });
  for (const mat of [coat, pants, skin, shoe, hair]) ps1(mat);

  const faceCanvas = document.createElement("canvas");
  faceCanvas.width = 32;
  faceCanvas.height = 32;
  const paint = faceCanvas.getContext("2d");
  paint.fillStyle = "#b9a492";
  paint.fillRect(0, 0, 32, 32);
  paint.fillStyle = "#100c0a";
  paint.fillRect(4, 8, 8, 8);
  paint.fillRect(20, 8, 8, 8);
  paint.fillRect(12, 22, 8, 3);
  const faceMap = new THREE.CanvasTexture(faceCanvas);
  faceMap.magFilter = THREE.NearestFilter;
  faceMap.minFilter = THREE.NearestFilter;
  faceMap.colorSpace = THREE.SRGBColorSpace;
  const face = new THREE.MeshLambertMaterial({ map: faceMap });
  ps1(face);

  const g = figure.mesh;
  const hips = new THREE.Mesh(new THREE.BoxGeometry(0.4, 0.22, 0.24), pants);
  hips.position.set(0, 0.96, 0);
  const torso = new THREE.Mesh(new THREE.BoxGeometry(0.48, 0.52, 0.28), coat);
  torso.position.set(0, 1.3, 0);
  const shoulders = new THREE.Mesh(new THREE.BoxGeometry(0.62, 0.14, 0.26), coat);
  shoulders.position.set(0, 1.52, 0);
  const head = new THREE.Mesh(new THREE.BoxGeometry(0.28, 0.32, 0.28), [skin, skin, hair, skin, face, skin]);
  head.position.set(0, 1.78, 0);
  g.add(hips, torso, shoulders, head);

  const hangArm = (side) => {
    const pivot = new THREE.Group();
    pivot.position.set(side * 0.34, 1.5, 0);
    pivot.rotation.z = side * -0.28;
    pivot.rotation.x = 0.2;
    const upper = new THREE.Mesh(new THREE.BoxGeometry(0.13, 0.32, 0.13), coat);
    upper.position.y = -0.16;
    const forearm = new THREE.Mesh(new THREE.BoxGeometry(0.11, 0.3, 0.12), coat);
    forearm.position.set(0, -0.46, 0.04);
    forearm.rotation.x = -0.45;
    const hand = new THREE.Mesh(new THREE.BoxGeometry(0.1, 0.1, 0.08), skin);
    hand.position.set(0, -0.62, 0.1);
    pivot.add(upper, forearm, hand);
    g.add(pivot);
  };
  hangArm(-1);
  hangArm(1);

  const makeLeg = (side) => {
    const thigh = new THREE.Mesh(new THREE.BoxGeometry(0.16, 0.4, 0.17), pants);
    thigh.position.set(side * 0.12, 0.7, 0);
    const shin = new THREE.Mesh(new THREE.BoxGeometry(0.14, 0.36, 0.15), pants);
    shin.position.set(side * 0.12, 0.32, 0.01);
    const boot = new THREE.Mesh(new THREE.BoxGeometry(0.15, 0.1, 0.26), shoe);
    boot.position.set(side * 0.12, 0.06, 0.04);
    g.add(thigh, shin, boot);
  };
  makeLeg(-1);
  makeLeg(1);

  g.position.y = -20;
  g.visible = false;
  scene.add(g);
  figure.head = head;
}
buildFigure();

const spots = [
  { x: 1.05, z: 3.15, tx: 6.2, tz: 8.2 },
  { x: 6.7, z: 8.7, tx: 1.5, tz: 3.6 },
  { x: 8.95, z: 1.05, tx: 11.05, tz: 7.2 },
  { x: 11.05, z: 14.5, tx: 8.95, tz: 6.2 },
  { x: 8.95, z: 12.2, tx: 11.05, tz: 4.2 },
  { x: 19.35, z: 2.15, tx: 15.2, tz: 4.2 },
  { x: 13.4, z: 6.5, tx: 18.6, tz: 2.2 },
  { x: 17.15, z: 14.15, tx: 13.4, tz: 10.2 },
  { x: 13.55, z: 13.6, tx: 16.2, tz: 10.2 },
  { x: 5.35, z: 17.55, tx: 13.4, tz: 22.2 },
  { x: 14.55, z: 23.7, tx: 7.2, tz: 18.4 },
  { x: 18.6, z: 19.2, tx: 16.2, tz: 19.6 },
  { x: -6.1, z: 39.8, tx: 4.2, tz: 30.2 },
  { x: 5.8, z: 29.1, tx: -4.2, tz: 38.4 },
  { x: -4.8, z: 29.4, tx: 2.4, tz: 39.6 },
  { x: 1.8, z: 39.4, tx: -5.6, tz: 31.2 },
  { x: 12.5, z: 30.2, tx: 12.6, tz: 35.5 },
  { x: 17.2, z: 38.4, tx: 12.8, tz: 34.2 },
  { x: 22.4, z: 42.2, tx: 16.4, tz: 37.5 },
];

function floorInfo(x, z) {
  if (x >= 4.2 && x <= 6.9 && z >= STAIR.z0 && z <= STAIR.z1) {
    const t = (z - STAIR.z0) / (STAIR.z1 - STAIR.z0);
    const step = Math.min(STAIR.count - 1, Math.max(0, Math.floor(t * STAIR.count)));
    return { y: -STAIR.drop * ((step + 1) / STAIR.count), name: "Лестница" };
  }
  for (let i = floors.length - 1; i >= 0; i--) {
    const f = floors[i];
    if (x >= f.x && x <= f.x2 && z >= f.z && z <= f.z2) return f;
  }
  return null;
}

function distToSeg(px, pz, x1, z1, x2, z2) {
  const dx = x2 - x1;
  const dz = z2 - z1;
  const l2 = dx * dx + dz * dz;
  let t = l2 < 1e-8 ? 0 : ((px - x1) * dx + (pz - z1) * dz) / l2;
  t = Math.max(0, Math.min(1, t));
  return Math.hypot(px - (x1 + t * dx), pz - (z1 + t * dz));
}

function doorBlocks(x, z) {
  if (hasKey) return false;
  return distToSeg(x, z, 3.05, 2, 4.95, 2) < RADIUS;
}

function stairBlocks(x, z) {
  if (hasLever) return false;
  return x > 4.3 && x < 6.85 && z > 20.75 && z < 21.25;
}

function woodsBlocks(x, z) {
  if (hasChain) return false;
  return x > 10.95 && x < 14.05 && z > 25.72 && z < 26.22;
}

function canWalk(x, z) {
  if (!floorInfo(x, z)) return false;
  for (const w of colliders) {
    if (distToSeg(x, z, w.x1, w.z1, w.x2, w.z2) < RADIUS) return false;
  }
  for (const s of solids) {
    if (x > s.minX - RADIUS && x < s.maxX + RADIUS && z > s.minZ - RADIUS && z < s.maxZ + RADIUS) return false;
  }
  return !doorBlocks(x, z) && !stairBlocks(x, z) && !woodsBlocks(x, z);
}

function ensureAudio() {
  if (audioCtx) return;
  const Ctx = window.AudioContext || window.webkitAudioContext;
  if (!Ctx) return;
  audioCtx = new Ctx();
  master = audioCtx.createGain();
  master.gain.value = 0.28;
  master.connect(audioCtx.destination);
  const o1 = audioCtx.createOscillator();
  const o2 = audioCtx.createOscillator();
  o1.type = "sine";
  o2.type = "sine";
  o1.frequency.value = 42;
  o2.frequency.value = 44.7;
  const filter = audioCtx.createBiquadFilter();
  filter.type = "lowpass";
  filter.frequency.value = 140;
  const gain = audioCtx.createGain();
  gain.gain.value = 0.08;
  o1.connect(filter);
  o2.connect(filter);
  filter.connect(gain);
  gain.connect(master);
  o1.start();
  o2.start();
  const len = audioCtx.sampleRate;
  noiseBuf = audioCtx.createBuffer(1, len, audioCtx.sampleRate);
  const data = noiseBuf.getChannelData(0);
  for (let i = 0; i < len; i++) data[i] = Math.random() * 2 - 1;
}

function tone(freq, dur, vol, type = "sine") {
  if (!audioCtx) return;
  const o = audioCtx.createOscillator();
  const g = audioCtx.createGain();
  o.type = type;
  o.frequency.setValueAtTime(Math.max(30, freq), audioCtx.currentTime);
  o.frequency.exponentialRampToValueAtTime(Math.max(28, freq * 0.55), audioCtx.currentTime + dur);
  g.gain.setValueAtTime(Math.max(0.001, vol), audioCtx.currentTime);
  g.gain.exponentialRampToValueAtTime(0.001, audioCtx.currentTime + dur);
  o.connect(g);
  g.connect(master);
  o.start();
  o.stop(audioCtx.currentTime + dur + 0.02);
}

function noiseHit(dur, vol, freq) {
  if (!audioCtx || !noiseBuf) return;
  const src = audioCtx.createBufferSource();
  src.buffer = noiseBuf;
  const filter = audioCtx.createBiquadFilter();
  filter.type = "bandpass";
  filter.frequency.value = freq;
  filter.Q.value = 0.7;
  const g = audioCtx.createGain();
  g.gain.setValueAtTime(Math.max(0.001, vol), audioCtx.currentTime);
  g.gain.exponentialRampToValueAtTime(0.001, audioCtx.currentTime + dur);
  src.connect(filter);
  filter.connect(g);
  g.connect(master);
  src.start();
  src.stop(audioCtx.currentTime + dur + 0.02);
}

function sting(power) {
  noiseHit(0.18, 0.35 * power, 1400);
  tone(90, 0.28, 0.18 * power, "sawtooth");
  tone(310, 0.16, 0.07 * power, "square");
  shake = Math.max(shake, 0.25 + power * 0.45);
  flash = Math.max(flash, power > 0.7 ? 0.42 : 0.16);
}

function placeFigure(spot, seconds) {
  const ground = floorInfo(spot.x, spot.z);
  if (!ground) return;
  figure.mode = "watch";
  figure.x = spot.x;
  figure.z = spot.z;
  figure.tx = spot.tx;
  figure.tz = spot.tz;
  figure.timer = seconds;
  figure.grace = 0.7;
  figure.stare = 0;
  figure.mesh.visible = true;
  figure.mesh.position.set(spot.x, ground.y, spot.z);
  noiseHit(0.45, 0.05, 700);
}

function vanish(loud) {
  const was = figure.mode !== "gone";
  figure.mode = "gone";
  figure.mesh.visible = false;
  figure.cooldown = 40 + Math.random() * 22;
  if (was && loud) sting(1);
}

function startLunge() {
  const dx = player.x - figure.x;
  const dz = player.z - figure.z;
  const d = Math.hypot(dx, dz) || 1;
  const reach = Math.max(0.45, Math.min(1.25, d - 1.15));
  figure.tx = figure.x + (dx / d) * reach;
  figure.tz = figure.z + (dz / d) * reach;
  figure.mode = "lunge";
  figure.timer = 0.36;
  sting(0.55);
}

function startBolt() {
  const forward = new THREE.Vector3();
  flatForward(forward);
  const side = Math.random() < 0.5 ? 1 : -1;
  figure.tx = player.x + forward.x * 2.4 + -forward.z * side * 3.2;
  figure.tz = player.z + forward.z * 2.4 + forward.x * side * 3.2;
  figure.mode = "bolt";
  figure.timer = 0.7;
  sting(0.85);
}

function lookAtSpot(x, z) {
  const dx = x - player.x;
  const dz = z - player.z;
  const dist = Math.hypot(dx, dz) || 0.001;
  const forward = new THREE.Vector3();
  flatForward(forward);
  return { dist, dot: (forward.x * dx + forward.z * dz) / dist };
}

function lineClear(x, z) {
  for (let i = 1; i <= 5; i++) {
    const t = i / 6;
    const px = player.x + (x - player.x) * t;
    const pz = player.z + (z - player.z) * t;
    if (!floorInfo(px, pz)) return false;
    for (const w of colliders) {
      if (distToSeg(px, pz, w.x1, w.z1, w.x2, w.z2) < 0.22) return false;
    }
  }
  return true;
}

function pickVisibleSpot() {
  let best = null;
  let bestScore = -999;
  for (const spot of spots) {
    if (!floorInfo(spot.x, spot.z)) continue;
    const { dist, dot } = lookAtSpot(spot.x, spot.z);
    if (dist < 4.2 || dist > 12 || dot < 0.42) continue;
    if (!lineClear(spot.x, spot.z)) continue;
    const score = -Math.abs(dot - 0.68) * 4 + Math.random() * 0.35;
    if (score > bestScore) {
      bestScore = score;
      best = spot;
    }
  }
  return best;
}

function trySpawn() {
  const spot = pickVisibleSpot();
  if (!spot) {
    figure.cooldown = 8;
    return;
  }
  placeFigure(spot, 2.4 + Math.random() * 2.2);
}

function updateFigure(dt) {
  if (figure.mode === "gone") {
    figure.cooldown -= dt;
    if (figure.cooldown <= 0) trySpawn();
    return;
  }
  const dx = player.x - figure.x;
  const dz = player.z - figure.z;
  const dist = Math.hypot(dx, dz) || 0.001;
  const forward = new THREE.Vector3();
  camera.getWorldDirection(forward);
  forward.y = 0;
  forward.normalize();
  const dot = forward.x * (dx / dist) + forward.z * (dz / dist);

  if (figure.mode === "watch") {
    figure.grace -= dt;
    figure.timer -= dt;
    const seen = dot > 0.72 && dist < 14;
    if (seen && figure.grace <= 0) figure.stare = (figure.stare || 0) + dt;
    else figure.stare = 0;
    const hold = hasShard ? 2.6 : 0.4;
    if (figure.stare > hold) {
      tone(70, 0.18, 0.07, "sine");
      vanish(false);
    } else if (figure.timer <= 0) vanish(false);
  } else if (figure.mode === "lunge" || figure.mode === "bolt") {
    const k = Math.min(1, dt * (figure.mode === "bolt" ? 6.5 : 9));
    figure.x += (figure.tx - figure.x) * k;
    figure.z += (figure.tz - figure.z) * k;
    figure.timer -= dt;
    const left = Math.hypot(figure.tx - figure.x, figure.tz - figure.z);
    if (figure.timer <= 0 || left < 0.25) vanish(dist < 8);
  }

  if (figure.mode === "gone") return;
  const ground = floorInfo(figure.x, figure.z);
  figure.mesh.visible = true;
  figure.mesh.position.set(figure.x, ground ? ground.y : figure.mesh.position.y, figure.z);
  figure.mesh.lookAt(player.x, figure.mesh.position.y, player.z);
  if (figure.head) {
    figure.head.rotation.z = Math.sin(performance.now() / 280) * 0.06;
    figure.head.rotation.x = 0;
  }
}

function flatForward(out) {
  camera.getWorldDirection(out);
  out.y = 0;
  if (out.lengthSq() < 1e-6) out.set(0, 0, -1);
  out.normalize();
  return out;
}

function nearestItem(maxDist) {
  const forward = new THREE.Vector3();
  flatForward(forward);
  let best = null;
  let bestD = maxDist;
  for (const item of items) {
    if (item.taken) continue;
    const dx = item.x - player.x;
    const dz = item.z - player.z;
    const dist = Math.hypot(dx, dz);
    if (dist > bestD) continue;
    const dot = (forward.x * dx + forward.z * dz) / (dist || 1);
    if (item.type !== "note" && dot < 0.25) continue;
    if (item.type === "note" && dot < 0.2) continue;
    best = item;
    bestD = dist;
  }
  return best;
}

function interact() {
  const item = nearestItem(1.7);
  if (!item || item.type === "note") return;
  if (item.type === "battery") {
    item.taken = true;
    item.mesh.visible = false;
    battery = Math.min(100, battery + 42);
    tone(520, 0.08, 0.08, "square");
  } else if (item.type === "lever") {
    item.taken = true;
    item.mesh.visible = false;
    hasLever = true;
    hatch.visible = false;
    tone(140, 0.16, 0.1, "square");
    hud.note.textContent = "Подвал открылся.";
    setTimeout(() => {
      if (hud.note.textContent === "Подвал открылся.") hud.note.textContent = "";
    }, 2200);
  } else if (item.type === "shard") {
    item.taken = true;
    item.mesh.visible = false;
    hasShard = true;
    tone(660, 0.1, 0.07, "square");
    hud.note.textContent = "Холодное стекло. Смотри на неё и ударь.";
    setTimeout(() => {
      if (hud.note.textContent === "Холодное стекло. Смотри на неё и ударь.") hud.note.textContent = "";
    }, 2600);
  } else if (item.type === "chain") {
    item.taken = true;
    item.mesh.visible = false;
    hasChain = true;
    woodsGate.visible = false;
    tone(160, 0.14, 0.08, "square");
    hud.note.textContent = "Цепь снята.";
    setTimeout(() => {
      if (hud.note.textContent === "Цепь снята.") hud.note.textContent = "";
    }, 2200);
  } else if (item.type === "key") {
    item.taken = true;
    item.mesh.visible = false;
    hasKey = true;
    tone(180, 0.2, 0.1, "square");
    noiseHit(0.3, 0.12, 200);
    hud.note.textContent = "Где-то открылась дверь.";
    setTimeout(() => {
      if (hud.note.textContent === "Где-то открылась дверь.") hud.note.textContent = "";
    }, 2600);
  }
}

function resetGame() {
  player.x = 4;
  player.z = 6;
  yaw = -Math.PI / 2;
  pitch = 0;
  battery = 100;
  lightOn = true;
  hasKey = false;
  hasLever = false;
  hasChain = false;
  hasShard = false;
  hatch.visible = true;
  woodsGate.visible = true;
  won = false;
  doorAngle = 0;
  viewY = 0;
  doorPivot.rotation.y = 0;
  hallIntro = false;
  lastRoom = "";
  figure.mode = "gone";
  figure.mesh.visible = false;
  figure.cooldown = 36;
  shake = 0;
  flash = 0;
  for (const item of items) {
    if (item.type === "note") continue;
    item.taken = false;
    item.mesh.visible = true;
  }
  hud.ending.hidden = true;
  hud.objective.textContent = "Рычаг от подвала лежит в кладовой.";
}

function resize() {
  const w = Math.max(160, Math.floor(window.innerWidth * 0.34));
  const h = Math.max(120, Math.floor(window.innerHeight * 0.34));
  renderer.setSize(w, h, false);
  camera.aspect = window.innerWidth / window.innerHeight;
  camera.updateProjectionMatrix();
}
window.addEventListener("resize", resize);
resize();

document.addEventListener("keydown", (e) => {
  keys[e.code] = true;
  if (e.repeat || !locked || won) return;
  if (e.code === "KeyF") {
    if (!lightOn && battery <= 0) {
      tone(90, 0.05, 0.05, "square");
      return;
    }
    lightOn = !lightOn;
    tone(lightOn ? 240 : 120, 0.05, 0.05, "square");
  }
  if (e.code === "KeyE") interact();
});
document.addEventListener("keyup", (e) => {
  keys[e.code] = false;
});

document.addEventListener("mousemove", (e) => {
  if (!locked || won) return;
  yaw -= e.movementX * 0.00215;
  pitch -= e.movementY * 0.0019;
  pitch = Math.max(-1.2, Math.min(1.2, pitch));
});

const PROLOGUE = [
  "Дождь закрыл фары, и я свернул к единственному свету на дороге.",
  "Дверь этого дома была приоткрыта. Я хотел только спросить, как выехать обратно.",
  "На пороге свет погас. Где-то внутри скрипнула половица.",
];
let proIndex = 0;

function showEnding(kind) {
  won = true;
  hud.endingKicker.textContent = kind === "break" ? "она сломалась" : "конец плёнки";
  hud.endingTitle.textContent = kind === "break" ? "Её больше нет" : "Ты вышел";
  hud.endingLead.textContent =
    kind === "break"
      ? "Ты не отвёл глаз. Осколок стал тёплым, и фигура рассыпалась. В доме тихо."
      : "Дверь за спиной закрылась. В углах крыльца никого нет. Пока.";
  hud.ending.hidden = false;
  hud.menu.classList.add("hidden");
  hud.prologue.hidden = true;
  document.exitPointerLock();
}

function banish() {
  if (!hasShard || won || figure.mode === "gone") return false;
  const { dot, dist } = lookAtSpot(figure.x, figure.z);
  if (dot < 0.7 || dist > 12) return false;
  figure.mode = "gone";
  figure.mesh.visible = false;
  flash = 0.9;
  shake = 0.85;
  tone(90, 0.4, 0.16, "sawtooth");
  noiseHit(0.45, 0.2, 90);
  showEnding("break");
  return true;
}

function openPrologue() {
  proIndex = 0;
  hud.proText.textContent = PROLOGUE[0];
  hud.proNext.textContent = "Дальше";
  hud.menu.classList.add("hidden");
  hud.prologue.hidden = false;
}

function advancePrologue() {
  proIndex += 1;
  if (proIndex >= PROLOGUE.length) {
    hud.prologue.hidden = true;
    begin();
    return;
  }
  hud.proText.textContent = PROLOGUE[proIndex];
  hud.proNext.textContent = proIndex === PROLOGUE.length - 1 ? "Войти" : "Дальше";
}

async function begin() {
  ensureAudio();
  if (audioCtx && audioCtx.state !== "running") await audioCtx.resume();
  if (won) resetGame();
  started = true;
  renderer.domElement.requestPointerLock();
}

hud.menuPlay.addEventListener("click", (event) => {
  event.stopPropagation();
  if (!started && !won) {
    openPrologue();
    return;
  }
  begin();
});
hud.proNext.addEventListener("click", (event) => {
  event.stopPropagation();
  advancePrologue();
});
hud.ending.addEventListener("click", begin);

document.addEventListener("mousedown", (e) => {
  if (e.button !== 0 || !locked || won) return;
  banish();
});

document.addEventListener("pointerlockchange", () => {
  locked = document.pointerLockElement === renderer.domElement;
  document.body.classList.toggle("playing", locked);
  document.body.classList.toggle("menu", !locked);
  if (locked) {
    hud.menu.classList.add("hidden");
    hud.prologue.hidden = true;
    hud.ending.hidden = true;
  } else if (!won) {
    hud.menu.classList.remove("hidden");
    if (started) {
      hud.menuKicker.textContent = "пауза";
      hud.menuLead.textContent = "Она всё ещё в доме.";
      hud.menuPlay.textContent = "Продолжить";
    } else {
      hud.menuKicker.textContent = "хоррор от первого лица";
      hud.menuLead.textContent = "Дождь загнал тебя в дом. Можно уйти с ключом. Можно разбить её осколком.";
      hud.menuPlay.textContent = "Играть";
    }
  }
});

const forward = new THREE.Vector3();
const right = new THREE.Vector3();

function update(dt) {
  dt = Math.min(dt, 0.05);
  if (locked && !won) {
    flatForward(forward);
    right.set(-forward.z, 0, forward.x);
    let mx = 0;
    let mz = 0;
    if (keys.KeyW || keys.ArrowUp) {
      mx += forward.x;
      mz += forward.z;
    }
    if (keys.KeyS || keys.ArrowDown) {
      mx -= forward.x;
      mz -= forward.z;
    }
    if (keys.KeyD || keys.ArrowRight) {
      mx += right.x;
      mz += right.z;
    }
    if (keys.KeyA || keys.ArrowLeft) {
      mx -= right.x;
      mz -= right.z;
    }
    const moving = mx !== 0 || mz !== 0;
    if (moving) {
      const len = Math.hypot(mx, mz) || 1;
      const running = keys.ShiftLeft || keys.ShiftRight;
      const speed = (running ? 3.7 : 2.15) * dt;
      mx = (mx / len) * speed;
      mz = (mz / len) * speed;
      if (canWalk(player.x + mx, player.z)) player.x += mx;
      if (canWalk(player.x, player.z + mz)) player.z += mz;
      stepTimer -= dt;
      if (stepTimer <= 0) {
        stepTimer = running ? 0.32 : 0.48;
        noiseHit(0.07, 0.1, 160 + Math.random() * 40);
      }
      bob += dt * (running ? 9 : 6.2);
    }

    if (!hallIntro && player.x > 8.45 && player.z > 3 && player.z < 9) {
      const spot = pickVisibleSpot();
      if (spot) {
        hallIntro = true;
        placeFigure(spot, 3.2);
      }
    }
    updateFigure(dt);

    if (hasKey) doorAngle = Math.min(1.35, doorAngle + dt * 1.4);
    doorPivot.rotation.y = -doorAngle;

    if (hasKey && player.z < -1.15 && player.x > 2.2 && player.x < 5.8) showEnding("leave");
  }

  const ground = floorInfo(player.x, player.z);
  const py = ground ? ground.y : viewY;
  viewY += (py - viewY) * Math.min(1, dt * 10);
  const bobY = keys.KeyW || keys.KeyA || keys.KeyS || keys.KeyD ? Math.sin(bob) * 0.045 : 0;
  shake = Math.max(0, shake - dt * 1.8);
  const sx = (Math.random() - 0.5) * shake * 0.12;
  const sy = (Math.random() - 0.5) * shake * 0.08;
  camera.position.set(player.x + sx, viewY + EYE + bobY + sy, player.z);
  camera.rotation.y = yaw;
  camera.rotation.x = pitch;

  const look = new THREE.Vector3();
  camera.getWorldDirection(look);
  spotTarget.position.copy(camera.position).addScaledVector(look, 5);

  if (lightOn && battery > 0 && locked && !won) {
    battery = Math.max(0, battery - dt * 1.15);
    if (battery <= 0) lightOn = false;
  }
  const dim = battery < 18 ? 0.45 + Math.random() * 0.55 : 1;
  spot.intensity = lightOn && battery > 0 ? 36 * dim : 0;

  const flicker = Math.random() < 0.035 ? Math.random() : 1;
  hallLight.light.intensity = 1.2 + flicker * 7;
  hallLight.bulb.material.color.setScalar(0.25 + flicker * 0.75);
  if (figure.mode !== "gone" && Math.random() < 0.04) {
    foyerLight.light.intensity = Math.random() < 0.5 ? 0.4 : 10;
    kitchenLight.light.intensity = Math.random() < 0.4 ? 0.3 : 7;
  } else {
    foyerLight.light.intensity = 10;
    kitchenLight.light.intensity = 7;
  }
  basementLight.light.intensity = 2.2 + Math.abs(Math.sin(performance.now() / 180)) * 4;
  tv.material.color.setHex(Math.random() < 0.03 ? 0xc8ffd0 : 0x031208);
  bedLight.light.intensity = tv.material.color.getHex() === 0xc8ffd0 ? 6 : 3.2;

  const roomName = ground ? ground.name : "";
  let fogD = 0.014;
  let fogC = 0x070605;
  if (roomName === "Подвал" || (ground && ground.y < -1.2)) {
    fogD = 0.042;
    fogC = 0x140606;
  } else if (roomName === "Чаща") {
    fogD = 0.026;
    fogC = 0x070806;
  } else if (roomName === "Коридор") {
    fogD = 0.02;
  } else if (roomName === "Ванная") {
    fogC = 0x06100c;
  }
  scene.fog.density += (fogD - scene.fog.density) * 0.04;
  scene.fog.color.lerp(new THREE.Color(fogC), 0.05);
  scene.background.copy(scene.fog.color);

  if (roomName && roomName !== lastRoom && locked) {
    lastRoom = roomName;
    hud.location.textContent = roomName;
    hud.location.classList.add("show");
    locTimer = 2.1;
  }
  if (locTimer > 0) {
    locTimer -= dt;
    if (locTimer <= 0) hud.location.classList.remove("show");
  }

  document.body.classList.toggle("watched", figure.mode !== "gone");
  const watchedDist = Math.hypot(figure.x - player.x, figure.z - player.z);
  if (figure.mode !== "gone" && watchedDist < 9 && locked) {
    heartTimer -= dt;
    const rate = watchedDist < 4 ? 0.34 : 0.62;
    if (heartTimer <= 0) {
      heartTimer = rate;
      tone(58, 0.09, 0.16, "sine");
      noiseHit(0.05, 0.08, 80);
    }
  }

  flash = Math.max(0, flash - dt * 1.6);
  hud.flash.style.opacity = String(flash);

  const bars = Math.round((battery / 100) * 8);
  hud.battery.textContent = `фонарик ${"█".repeat(bars)}${"░".repeat(8 - bars)}`;
  hud.battery.classList.toggle("warn", battery < 25 || !lightOn);

  if (hasKey) hud.objective.textContent = "Парадная открыта. Уходи.";
  else if (!hasLever) hud.objective.textContent = "Рычаг от подвала лежит в кладовой.";
  else if (!hasChain) hud.objective.textContent = "В подвале ключ от цепи. Чаща за кухней.";
  else hud.objective.textContent = "Цепь снята. Ключ от двери лежит в чаще.";
  if (hasShard && !hasKey) hud.objective.textContent += " Осколок при тебе: смотри и бей.";

  const item = locked && !won ? nearestItem(1.8) : null;
  if (item && item.type === "key") hud.prompt.textContent = "E — взять ключ";
  else if (item && item.type === "lever") hud.prompt.textContent = "E — взять рычаг";
  else if (item && item.type === "chain") hud.prompt.textContent = "E — взять ключ от цепи";
  else if (item && item.type === "shard") hud.prompt.textContent = "E — взять осколок";
  else if (item && item.type === "battery") hud.prompt.textContent = "E — батарейка";
  else hud.prompt.textContent = "";
  if (!hud.prompt.textContent && hasShard && figure.mode !== "gone") {
    const gaze = lookAtSpot(figure.x, figure.z);
    if (gaze.dot > 0.7 && gaze.dist < 12) hud.prompt.textContent = "ЛКМ — ударить осколком";
  }
  if (item && item.type === "note") hud.note.textContent = item.text;
  else if (
    hud.note.textContent !== "Где-то открылась дверь." &&
    hud.note.textContent !== "Подвал открылся." &&
    hud.note.textContent !== "Холодное стекло. Смотри на неё и ударь." &&
    hud.note.textContent !== "Цепь снята."
  ) hud.note.textContent = "";

  const nearFigure = figure.mode !== "gone" && watchedDist < 7;
  if (nearFigure && Math.random() < dt * 2) noiseHit(0.12, 0.03, 500);
}

function frame() {
  const dt = clock.getDelta();
  update(dt);
  renderer.render(scene, camera);
  requestAnimationFrame(frame);
}

document.body.classList.add("menu");
requestAnimationFrame(frame);

window.addEventListener("unhandledrejection", (event) => {
  hud.boot.textContent = "Не удалось загрузить игру. Обнови страницу.";
  console.error(event.reason);
});
