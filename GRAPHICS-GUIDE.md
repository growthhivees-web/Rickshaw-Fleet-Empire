# GRAPHICS-GUIDE.md — Rickshaw Fleet Empire Graphics Guide

> Target: **Screenshot 1** (Suzy's Food Restaurant). Avoid: **Screenshot 2** (dhaba).

## Screenshot 1 vs Screenshot 2

| Point | Screenshot 1 — TARGET ✓ | Screenshot 2 — AVOID ✗ |
|---|---|---|
| Feel | Saaf, bright, cheerful | Dull, bhoora, dhundla |
| Floor | Cream `#F5E6C8`, saaf | Mitti-bhoora, ganda |
| Walls | Bright blue `#3B5BDB` | Bhoora-beige, be-rang |
| Lighting | Warm bright daylight | Flat, kam roshni |
| Shadows | Soft, halki, naram | Sakht kaali ya bilkul nahi |
| Characters | Gol-mol, chubby, bade sar, muskurate | Patle / be-shakal |
| Colours | Rang-birange, saturated | Sab ek hi bhoora rang |
| Sky | Halka neela, bright | Grey / bhoora, hazy |
| Mood | Mazedaar, khelne ka dil kare | Udaas, purana |
| Readability | Door se bhi saaf samajh aaye | Pehchanana mushkil |

**Rule: scene Screenshot 2 jaisa lagne lage to palette aur lighting wapas Screenshot 1 wali kar do.**

## Bright Palette — Hex Codes

| Colour | Hex | Use |
|---|---|---|
| Cream Floor | `#F5E6C8` | Floor, footpath, market floor |
| Wall Blue | `#3B5BDB` | Buildings, dukaan board background |
| Sky Blue | `#87CEEB` | Aasmaan, background |
| Road Dark | `#3D3D5C` | Sadak (gegra neela-grey, kaala nahi) |
| Road Line Yellow | `#FFD93D` | Sadak ki beech wali line |
| Grass Green | `#7ED957` | Ghaas, park |
| Rickshaw Yellow | `#FFC300` | Rickshaw body — hero colour |
| Rickshaw Green | `#2ECC71` | Rickshaw canopy / chhat |
| Wood Brown | `#A67C52` | Stall, bench, darwaza (halka brown) |
| Cash Green | `#27AE60` | Coins, money stack, paisa UI |
| Coin Gold | `#FFD700` | Coin chamak, +₹ popup |
| Roof Red | `#E63946` | Chhatein, awning laal patti |
| Skin Tone | `#FFDAB9` | Characters ki skin |
| Shirt Orange | `#FF8C42` | Driver ki shirt |
| Passenger Pink | `#FF6B9D` | Passenger ke kapde |

**Palette rules:** Ground kabhi dark brown mat karo — hamesha cream `#F5E6C8` ya grass `#7ED957`. Kaala sirf wheels/outlines ke liye. Har scene mein kam se kam 4 bright rang (yellow, green, blue, red). Saturation high rakho. Brown sirf WoodBrown `#A67C52`.

## URP Lighting

- **Pipeline:** URP, `UniversalRenderPipelineAsset`.
- **Directional Light:** warm white `#FFF2D9`, intensity 1.0–1.2, rotation X 50°, Y 30°.
- **Ambient:** bright — Environment Lighting Source: Color `#E8F4FF`, intensity 1.0.
- **Soft Shadows:** ON — Directional Light → Shadows → Soft, resolution Medium/High.
- **MSAA:** 4x — URP Asset mein Anti Aliasing (MSAA) = 4x.
- **Fog:** OFF ya bahut halki — fog se Screenshot 2 wala look aata hai.
- **Post-processing:** halka Bloom optional — zyada bloom dhundla karta hai.
- **Skybox:** bright blue gradient / URP procedural sky — grey sky kabhi nahi.

## Camera

- **Angle:** isometric — horizontal 45deg, downward tilt 30deg.
- **Position:** rickshaw screen centre mein, bada aur saaf — chhota nahi.
- **Projection:** Perspective, FOV 50–60 (Orthographic bhi chalega agar saaf dikhe).
- **Orientation:** portrait 9:16 — UI notch / safe area ke andar ho.
- **Zoom:** rickshaw + 2–3 buildings + road ek frame mein aayein.
- **Follow:** camera rickshaw ko smoothly follow kare, jump na kare.

## Materials — Flat Smooth

- **Style:** flat, smooth, low-poly — koi realistic/dark texture nahi.
- **Shader:** URP Lit, Smoothness 0.3–0.6, Metallic 0.0.
- **Textures:** solid colours preferred; texture ho to halki, bright, clean.
- **Repo materials:** `Assets/Art/Materials/` mein 8 tayyar materials — FloorCream, WallBlue, RoadDark, GrassGreen, RickshawYellow, RickshawGreen, WoodBrown, CashGreen. List: `Palette.md`.
- **Outlines:** halke dark outlines, sirf readability ke liye.

## Characters

- **Style:** gol-mol, bade sar, chhoti body, simple muskurata chehra (Screenshot 1 jaisa).
- **Driver:** orange shirt `#FF8C42`, blue pants, cap; passenger aaye to wave kare.
- **Passengers:** alag-alag bright kapde (pink, green, blue, yellow).
- **Animation (abhi):** procedural bobbing / walk-in-place — Mixamo animations missing hain, `TODO: Mixamo animation` hooks chhodein.

## UI Style

- **Fonts:** Baloo 2 headings, Poppins body, Fredoka numbers.
- **Buttons:** gol kinare, bright rang, bade.
- **Coin counter:** upar, Cash Green `#27AE60` background, Coin Gold `#FFD700` icon.
- **Panels:** cream `#F5E6C8` background, halki shadow, gol kinare.
- **Popups (+₹20):** Coin Gold, bade, upar float karke gayab hon.

## Fix List — scene dull lage to check karein

1. Ground dark brown? → Cream `#F5E6C8` / Grass `#7ED957` karo.
2. Lighting kam? → Directional 1.0–1.2, ambient bright karo.
3. Shadows sakht kaali? → Soft Shadows ON karo.
4. Rang pheeke? → Saturation badhao, palette hex se match karo.
5. Fog on? → OFF karo. 6. Sky grey? → Sky Blue `#87CEEB` karo.
6. Rickshaw chhota? → Camera zoom in, centre mein lao.
7. Sab ek rang ka? → 4 bright rang add karo.
8. Scene dhundla? → Bloom kam karo, MSAA 4x check karo.
9. Characters be-shakal? → Gol-mol style, bade sar, muskurata chehra — Screenshot 1 dekho.
