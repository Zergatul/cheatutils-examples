/*
* This script automatically harvests wheat and replants seeds
*/

// uncomment below condition if you need delay
/*if (game.getTick() % 5 != 0) {
    return;
}*/
// checking blocks not more than 1 block difference on Y level
if (math.abs(player.getY() - y) > 1) {
    return;
}
if (game.blocks.canBeReplaced(x, y, z)) {
    if (game.blocks.getId(x, y - 1, z) == "minecraft:farmland") {
        blockAutomation.useItem("wheat_seeds", BlockPlacingMethod.FROM_TOP);
    }
}

if (game.blocks.getId(x, y, z) == "minecraft:wheat") {
    if (game.blocks.getIntegerTag(x, y, z, "age") == 7) {
        blockAutomation.breakBlockAutoTool();
    }
}