# GDIM 31 Final: 2D
## Devlogs
### Milestone 1

One of the challenges that I faced during the project was all about the kick. The instructions were clear that if I followed them directly, I would not have any trouble. But the thing is It was challenging for me to organize and identify each codes to connect each other and putting them specific part so it could work. To solve these problems, I checked previous games where the player had to kick the rat and it tirggers to explode and spread. Since, for the final project, I had to do it all by myself, it was difficult to find the issues that I faced. Nevertheless, I looked back at the previous projects to actually get the function to work. Especially for KickAttack, it was hard to connect. The first time, I directly connected with the player, but it did not work because it was supposed to be on the LeftKick and RightKick. Which was confusing, but I noticed since they make the rigidbody to identify whether it hit the gameObject, it triggers to kick it and kickable objects would trigger to explode as it touches with the player.


### Milestone 2
TODO.

## Playtesting Reports
### Milestone 1
#### Report 1

Playtest: Overall, the game is well structured, as I could see the check marks and the objects to kick. I liked the smooth animations that the player has. All the objects are clearly organized. Some of the improvements would be to the platform, where currently the player is like floating. It would be great if it visually showed that the player is touching the ground. Also, I think you set up the screen size incorrectly, so I could not see the full screen. Make sure to adjust that. I like the decoration; I could easily identify the floor and the wall. Overall, the game is well-designed, so most of the game objects are clear.


#### Report 2

Playtest: For this project it was clear and all the materials are included which I could simply figure out which part is which. I like the design of the map it is unqiue and well designed. One of the improvement could be add more animations to make it more smoother so that the animations are not weird. Overall, jumps and kicking the objects are pretty clear and well built. I am excited to playtest the final project.

### Milestone 2

For the Milestone 2, I had difficulty on the items as the KickAttack() hits the Kickable() obejects, have the VFX effect with the explosion, but also having the scores on it depends on the rarity. First of all, I thought the visual elements of the score board should be in the HUD, so that it could display the scores, but as I mention in the HUD, it did not changed, because I had to also work on the GameController() and Kickable(), which struggled me as I thought I had to work on the HD script. Nevertheless, as the score should be changed by the trigger which means that the Kickable() items should be triggered to add the score point. According to the information, I had to use enum, to categorize the rarity, and applying to the display was related. In GameController() the switch statement adjust the score that is displayed in HD. 

#### Report 1
TODO.

#### Report 2
TODO.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)