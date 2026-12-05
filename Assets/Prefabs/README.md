# Prefabs — Rickshaw Fleet Empire

> Is folder mein **koi .prefab binary nahi hai** — sirf notes hain.
> Prefabs Unity Editor mein `SceneBuilder` / `RickshawBuilder` script se
> banaye jayenge (runtime ya editor-time, `Assets/Art/Models/` ke neeche
> wale models se). Har prefab ke neeche likha hai: kya hoga, kis model
> se banega, aur kin components ki zaroorat hai.

## 1. RickshawPlaceholder
- **Kya hoga:** Hero vehicle ka temporary placeholder — jab tak asli
  rickshaw model download nahi hota, isi se scene, routes, camera aur
  economy test hogi.
- **Kis model se:** **Abhi koi rickshaw model pack mein NAHI hai**
  (dekhein `01_3D_Models/Rickshaws/README_RICKSHAW_MISSING.txt`).
  Best match: Sketchfab "Autorikshaw - Indian Tuk Tuk" by bhagathartworks
  (CC-BY 4.0) — free Sketchfab login se download karna hai, phir is
  prefab mein swap kar dena hai.
- **Tab tak placeholder:** Kenney Car Kit `taxi.fbx` ko 0.8 scale par
  use karein (sirf size/position test ke liye), ya 3 boxes se bani
  simple body (base + canopy + 3 wheels). `taxi.fbx` ko final game
  mein rickshaw **mat** batayein — woh sirf traffic car hai.
- **Components:** Rigidbody (kinematic), BoxCollider, `RickshawController`,
  `FareMeter` (UI), horn AudioSource (`sfx_rickshaw_horn`).
- **Builder:** `RickshawBuilder.BuildRickshawPlaceholder()`.

## 2. Driver
- **Kya hoga:** Rickshaw chalane wala character — driver seat par
  baitha, steering pose, route start par rickshaw ke saath spawn.
- **Kis model se:** `Models/Quaternius/driver_01.fbx` (default driver)
  ya `driver_02.fbx` (dusra driver skin). Dono animated hain
  (Quaternius Ultimate Animated Character Pack, 12 animation takes).
- **Components:** Animator (Avatar: driver rig; clips: Idle / Walk /
  Sit), CapsuleCollider, `DriverAI` (route follow, pickup/drop).
- **Builder:** `RickshawBuilder.BuildDriver(driver_01)`.

## 3. Passenger
- **Kya hoga:** Route stops par khada hua passenger — rickshaw aate
  hi chadhta hai, destination par utarta hai, fare deta hai.
- **Kis model se:** Route ke hisaab se:
  - Market route: `passenger_market.fbx`
  - University route: `passenger_student.fbx`
  - Airport route: `passenger_traveler.fbx`
  - Eid event: `passenger_eid.fbx`
- **Components:** Animator (Idle / Walk / Sit clips), `PassengerAI`
  (wait → board → ride → alight → pay), fare popup trigger.
- **Builder:** `RickshawBuilder.BuildPassenger(variant)`.

## 4. CashBundle
- **Kya hoga:** Fare milne par rickshaw/counter par dikhne wala
  cash ka stack — coins + notes, pickup par `sfx_coin_collect`
  bajega aur coin counter badhega.
- **Kis model se:** `Models/Poly/cash-register.glb` (market stall /
  garage counter prop) + `Models/Poly/lantern_hooded.glb` nahi —
  cash stack ke liye **koi alag money-stack model pack mein nahi**,
  is liye CashBundle ko 3 stacked boxes + 1 cylinder (coin roll)
  se `RickshawBuilder` mein banayein, gold material ke saath.
  Cash register GLB sirf MarketStall / garage counter par prop
  ke tor par use hoga.
- **Components:** MeshRenderer (gold), `CashPickup` (trigger, auto-collect),
  particle burst (Kenney Particle Pack jaisa simple burst — optional).
- **Builder:** `RickshawBuilder.BuildCashBundle()`.

## 5. MarketStall
- **Kya hoga:** Bada Bazaar Market zone ka stall — sabzi/phhal ka
  thela, route ka start/end point, passengers yahan spawn honge.
- **Kis model se:** `Models/Poly/umbrella_bangasa.glb` (stall ki chhat),
  `Models/Poly/cash-register.glb` (counter), `Models/Poly/lantern_hooded.glb`
  (shaam ki roshni), Kenney Suburban `planter.fbx` + Nature
  `plant_bush.fbx` (side decoration). Note: alag market-stall model
  pack mein nahi — stall ki table/boxes `RickshawBuilder` mein
  Kenney boxes se banani hongi.
- **Components:** BoxCollider (stall counter), `ZonePoint`
  (type: Market), passenger spawn point, arrival par
  `sfx_route_complete` bajayein.
- **Builder:** `SceneBuilder.BuildMarketStall()`.

## 6. UniversityGate
- **Kya hoga:** City University Campus zone ka main gate — route ka
  stop, students yahan se chadhte/utarte hain.
- **Kis model se:** Kenney Roads `road-sign-street.fbx` (campus board
  jaisa), Kenney Suburban `fence.fbx` + `fence-low.fbx` (gate ki
  boundary), `path-long.fbx` (gate se andar ka rasta), Nature
  `tree_large` nahi — `tree_default.fbx` / `tree_oak.fbx` (gate ke
  dono taraf). Koi alag gate model pack mein nahi — 2 pillars
  (`road-side` + `fence`) se gate frame `SceneBuilder` mein banayein.
- **Components:** `ZonePoint` (type: University), student spawn point,
  `sfx_route_complete` on arrival.
- **Builder:** `SceneBuilder.BuildUniversityGate()`.

## 7. AirportTerminal
- **Kya hoga:** Metro International Airport zone ka terminal building
  + runway side prop — traveler passengers yahan se aate hain.
- **Kis model se:** `Models/Poly/airplane_single_engine.glb` (runway
  ke paas khada plane), `Models/Poly/luggage-trolley-0bb740.glb`
  (terminal ke bahar trolley), Kenney Roads `road-straight.fbx` /
  `road-square.fbx` (terminal forecourt), `traffic-light.fbx`.
  Terminal building khud Kenney Building Kit se nahi liya gaya
  (size control) — forecourt + sign se terminal dikhayein, ya
  Building Kit baad mein add karein.
- **Components:** `ZonePoint` (type: Airport), traveler spawn point,
  trolley prop (static), plane prop (static, slow propeller spin —
  optional Animator).
- **Builder:** `SceneBuilder.BuildAirportTerminal()`.

## Aam notes
- **Scale:** Kenney models 1 unit = 1 m (approx). Quaternius characters
  ~1.8 m. GLB (Poly/Polyfork) import par scale check karein — Unity
  mein GLB ka default scale 1 hota hai, zaroorat par 0.5–2 adjust karein.
- **Materials:** Kenney FBX vertex colours use karte hain — koi texture
  file copy nahi ki gayi, URP/HDRP mein Vertex Color material lagayein.
- **Animations:** Quaternius FBX mein 12 animation takes hain
  (Idle, Walk, Run, Sit waghera) — Animator Controller mein sirf
  zaroori clips rakhein.
- **Audio:** Prefab ke AudioSource mein `Assets/Art/Audio/SFX/` ke
  clips lagayein; Music `Audio/Music/` se `AudioManager` ke zariye.
- **Missing (baad mein download karna hai):** hero rickshaw FBX
  (Sketchfab, CC-BY 4.0), Mixamo animations (Adobe account),
  alag money-stack model, alag market-stall model, bus model.
