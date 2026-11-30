# GAM102 In-Engine Diorama project notes
doc for planning out what specifically i need to code/implement into the game
## ~~camera~~
- ~~camera states to focus on different parts of the stage~~
    1. ~~enemy focus camera~~
    2. ~~4 party focus cameras~~
    3. ~~party target selection camera~~
## UI [working on currently]
- In-Battle UI [working on currently]
    - action selection [working on currently] (need to add cost requirements on buttons) (also maybe an icon for the skill type)
    - ~~HP / SP~~
        - ~~i DO need to put the enemy status bars in world space instead of it being an overlay though~~ (unnecessary)
- check screen UI
    - weaknesses / resists
    - known moves
    - stats
    - HP
    - ~~potentially more i think i need to boot up a persona game~~ (pretty sure i have everything down)
## ~~databases~~
- ~~skill dictionary~~
    1. ~~element~~
    2. ~~type [atk / support / heal]~~
    3. ~~target side [party / enemy]~~
    4. ~~targets [single / aoe]~~
    5. ~~base dmg [dmg/ heal / null]~~
    6. ~~stat changes [ATK / DEF / SPD / null]~~
    7. ~~stat state [+ / - / null]~~
- ~~entity to skill dictionary~~
- ~~weaknesses / resists dictionary~~
    - ~~this now includes entity stats too, an entity affinities dictionary if you will~~
- ~~dmg calculations (tbh why is dmg calc in databases lol)~~
    - ~~technical damage~~
        - ~~must check enemy status and compare it to elements~~
        - ~~is 2x dmg on top of any other dmg multipliers if hits a technical~~
## animations
- enemy animations
    - attack
    - hit
    - killed
    - downed
    - idle
- ally animations
    - idle
    - attack
    - hit
    - downed
    - killed
- particle effects for moves if there's time
  
## music
- either unity asset store music or if you have time just make your own
- sound effects for skills maybe

## ~~battle handler~~
- ~~logic for guard~~
- ~~logic for technical (status effects)~~
- ~~logic for tarukaja / rakunda and stuff~~

might be a helpful: https://theliquidfire.com/2015/07/13/ability-menu/
