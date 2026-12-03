# REALDRIVE 8D — Project Plan

## Vision
An offline, single-player, mobile-first driving simulator built with Unity 6, C#, and URP. The experience combines realistic driving, manual transmission, vehicle damage and repair, career progression, and immersive spatial audio.

## Platform and performance
- Android, landscape orientation.
- Offline-first gameplay and local career saves.
- Scalable quality settings for low-, mid-, and high-range devices.
- Profile on representative Android hardware throughout development.

## Driving systems
- Full manual transmission: clutch, H-pattern gears, bite point, stalling, hill starts, and engine braking.
- Assisted manual and automatic options.
- Steering, throttle, brake, indicators, lights, wipers, and dashboard controls.
- Handling affected by tyres, suspension, braking, speed, and weather.
- Collisions create visible damage and may affect performance.
- Planned flat garage repair price: 500 Prime Coins (PC).

## World districts
1. Metro City: urban streets, roundabouts, traffic lights, markets, neighbourhoods, parking, and fuel stations.
2. Rural District: villages, narrow roads, dirt tracks, bridges, and farms.
3. Highway District: dual carriageways, service areas, toll gates, buses, and trucks.
4. Mountain and Canyon: steep gradients, hairpins, narrow roads, and hill-start challenges.

Use streaming, LOD, occlusion, and object pooling for mobile performance.

## Career
Beginner, Licensed, Professional, Advanced, and Champion.
Missions include clutch lessons, parking tests, taxi service, cargo delivery, highway journeys, hill challenges, night driving, and precision tests.

## Prime Coins
- New career receives a one-time 1,000 PC welcome bonus.
- Earn PC from missions, tests, jobs, challenges, and achievements.
- Spend PC on vehicles, unlocks, customization, upgrades, and repairs.
- PC is an in-game currency only; no real-money cash-out or cash rewards.
- Include one starter vehicle because the welcome bonus is below planned catalogue prices.

## Planned vehicle catalogue
Prices are provisional.

| Class | Vehicles | Prices |
|---|---|---|
| Sedan | BMW, Audi, Honda, Toyota | 4,500; 4,200; 2,800; 3,000 PC |
| Muscle / performance | Dodge, Mustang, Nissan, BMW | 6,500; 6,800; 7,000; 7,200 PC |
| Supercar | Ferrari, Porsche | 15,000; 13,500 PC |
| Bus | Coaster, HiAce | 8,000; 5,500 PC |
| Truck | RAM, Ford, Hilux | 7,500; 7,000; 5,000 PC |

Choose exact vehicle variants and use original or properly licensed models, sounds, and branding.

## Weather and audio
Sunny, rain, heavy rain, fog, and dust. Conditions affect visibility and grip. Headlights, indicators, brake lights, dashboard lighting, and wipers should function.
Use spatialized engine, tyre, road, cabin, collision, traffic, and environment audio, with stereo fallback.

## Saving
Save career progress, wallet balance, owned and selected vehicles, settings, and progression locally. The game must remain playable offline.

## Development approach
Build a small playable vertical slice first. Keep systems modular and data-driven. A feature is not complete until implemented and tested in a Unity build.
