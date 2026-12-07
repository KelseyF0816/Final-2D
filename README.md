# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
One technical problem I encountered was managing story progression and scoring at the same time. My game contains four separate story sections, each related to a different organ. For each organ, I designed two different objects that can trigger the same story. However, these objects have different rarities and are worth different points. For example, kicking either the puzzle or the maze triggers the Brain storyline, but the puzzle gives the player two points while the maze gives three. I wanted players to have the freedom to choose which object to kick and which storyline to explore first, while preventing them from completing the same storyline or earning points from the same organ twice. In order to solve this problem, I decided to track the organ type and item rarity separately in my `TradeItem` script. The `Organ` property determines which storyline is triggered, while `ItemRarity` determines how many points the player receives. In the `TryTrade()` method of my `AuctionGameplay` script, I use the `_completed` list to check whether the corresponding organ has already been traded. If it has not, the game records the organ as completed, updates the checklist, and uses a `switch` statement to award points based on the object's rarity. I also use `UpdateScore()` to update the score displayed on the screen. It allows me to connect different objects to the same storyline while keeping their individual point values and preventing duplicate rewards.

### Milestone 2
While testing the game, I noticed that after I completed the fourth organ story, the ending appeared correctly, but the music switched back to the gameplay music. The music worked fine in all the other story sections, so I thought something might be wrong with the scene transition. When I checked my code, I found the problem in the SceneUnloaded() method in my BackgroundMusic script. The ending scene loads before the previous story scene closes, which means both scenes are loaded at the same time for a short period. When the previous story scene closes, the method switches back to the gameplay music because the gameplay scene is still loaded in the background. Thus, I added a condition to check if any story scene is still loaded before changing the music. After making this change, the music played correctly throughout the game.

## Playtesting Reports
### Milestone 1
#### Report 1
Playtest report for Hai HU:
I liked the changes to the player character. The new design was fun and creative. I also liked the colorful room and the item icons on the checklist. The 30 second timer made the gameplay more exciting, and the results screen clearly showed how different item rarities affected the final score. A small issue I encountered while playing was that the itch.io sidebar buttons covered part of the timer and checklist in Safari. However, once I switched to fullscreen, I could see everything clearly.

#### Report 2
Playtest report for Xiangyi Lu:
I liked the new food theme, which was interesting and creative, especially the addition of poisonous mushrooms and different types of food. These changes made the game more fun to play.
One thing I noticed was that before I pressed Start, the score labels behind the menu all displayed “New Text.” They worked correctly once the game started, but I think hiding the score display until the round begins would make the starting screen look cleaner.

### Milestone 2
#### Report 1
Playtest report for Xiangyi Lu:
I enjoyed playing this game again. The food theme is still very interesting, and I like how the different types of food make the gameplay more engaging. The movement and kicking controls are easy to understand, and jumping between platforms to collect different items makes the game fun to explore.

An issue I'm confused that during this playtest was that the player could jump outside the main background into the plain brown area with no decorations? I am not sure if this is intentional or a bug, but adding a boundary to keep the player within the designed game area might make the game feel more polished. 

#### Report 2
Playtest report for Qishu Huang:
The overall design of the game is cool, especially the colorful trees and the castle. The environment reminded me of a fantasy candy world, and exploring the map is interesting. The character can also jump and kick, which makes the exploration more fun.
When I started the game, I noticed the timer but was not sure what my goal was or which keys to use. I think adding a brief introduction to the gameplay and controls would be helpful. 

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)