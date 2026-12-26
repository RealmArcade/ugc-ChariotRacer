namespace Realm.Maps;

using Realm.MapAPI;

public partial class MapScript
{
    /// <summary>
    ///     Publishes the rules pages the in-game help panel shows. The pages stay in this order, so the first one is the
    ///     page a player lands on when the menu opens.
    /// </summary>
    private void RegisterInstructions(IGameAPI api)
    {
        api.AddInstructionsSection("The Race",
            "An 8-player race from Lantern Plaza to the Moonrift summit.\n\n"
            + "A match opens in the garage, where every human driver picks a car and one workshop part. The host chooses the number of laps and starts the "
            + "race. The first driver to cross the finish-line wins\n\n"
            + "[b]Controls[/b] — A/D steer, A+D brake, Q boost, E crystal power, R repair.");

        api.AddInstructionsSection("Garage",
            "The garage allows players to pick their car and choose an upgrade. Each car and upgrade adjusts the car stats (max speed, acceleration, recovery, grip, etc)");

        api.AddInstructionsSection("Driving and Boost",
            "Hold [b]A[/b] or [b]D[/b] to steer. Release to go straight, and hold both to brake — useful before a "
            + "tight corner. The car drifts more under boost, and dirt beyond the road edge costs both speed and grip, "
            + "so boost on the straights and brake before the switchbacks.\n\n"
            + "[b]Q — Ember Drive[/b] gives a two-second boost, and you start with one charge. It then needs "
            + "recharging, in either of two ways:\n"
            + "• [b]Slipstream[/b] — follow a rival closely for 1.5 seconds, then change lane and press Q.\n"
            + "• [b]Blue arrows[/b] — cross a recharge gate in the lane announced as left, centre or right. The gate "
            + "also gives a small push.\n\n"
            + "[b]Orange crosses[/b] are hot coals: they slow an unshielded car for about 1.4 seconds. A gate's blue "
            + "arrows show its recharge lane, its orange crosses show the hot-coal lane, and the third lane is "
            + "neutral.\n\n"
            + "[b]Launch[/b] — press Q during the final 0.65 seconds of the countdown to start at speed. Pressing "
            + "sooner uses up the attempt; if GO arrives without a launch, you start from a standstill.");

        api.AddInstructionsSection("The Track",
            "The circuit runs through four districts from Lantern Plaza to the Moonrift summit.\n\n"
            + "[b]Jump ramps[/b] — four ramps launch the field over gaps. Aim for the centre stripes: only the middle "
            + "lane arms the ramp for the long jump. Miss the stripes and you fall into the gap.\n\n"
            + "[b]Exposed ledges[/b] — six cliff sections have no barrier. Run wide there and you go over the "
            + "side.\n\n"
            + "[b]Falls[/b] — you return to the last checkpoint you passed with 25 points of chassis damage and no "
            + "speed. Damage weakens the engine; at zero integrity you still drive, but only at 12% of normal top "
            + "speed.\n\n"
            + "[b]Coins and repair[/b] — coins sit on the inside of bends and on the dirt shoulders, and respawn after "
            + "7 seconds. Each coin held adds 2% to top speed. [b]R — Repair Chassis[/b] spends 3 coins to restore 10 integrity, up to 100.\n\n"
            + "[b]Checkpoints[/b] — every waypoint you pass becomes your checkpoint, so a fall only sends you back to "
            + "the last one.");

        api.AddInstructionsSection("Crystal Powers",
            "Rows of five crystals lie across the track. Drive through a crystal when your power slot is empty to store "
            + "a random power, then press [b]E[/b] to use it. A stored power must be used before you can take another, "
            + "and crystals respawn after 7 seconds.\n\n"
            + "Powers are weighted by position: drivers near the back have better odds of the strong ones, while the "
            + "leader more often draws grip or a shield. Rival powers slow you or block your boost without damaging the "
            + "chassis.\n\n"
            + "• [b]Rally tyres[/b] — extra grip for 4 seconds.\n"
            + "• [b]Ember shield[/b] — 6 seconds of immunity to rival powers, and it clears any slow or jam.\n"
            + "• [b]Frost bolt[/b] — targeted: heavy slow on one rival.\n"
            + "• [b]Disruptor dart[/b] — targeted: blocks one rival's boost for 5 seconds.\n"
            + "• [b]Shockwave[/b] — briefly slows every rival.\n"
            + "• [b]Blackout[/b] — blocks every rival's boost for 2.5 seconds.\n"
            + "• [b]Ember mines[/b] — four drops; each E leaves a mine behind you that lasts 14 seconds and slows the "
            + "first rival to touch it for 5 seconds.\n"
            + "• [b]Winterlock[/b] — halves one rival’s speed for 5 seconds. Cooldown: 8 seconds.\n\n"
            + "[b]E[/b] automatically targets the racer directly ahead or, if you lead, second place. "
            + "Use your shield during the 1.5-second warning to block an attack.");
    }
}
