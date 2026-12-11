namespace SallyFaceAccess;

/// <summary>Episode 4 names. The two versions of the building ("04_2_", "04_os_") reuse the generated apartment names.</summary>
internal static partial class WorldTables
{
    static partial void Episode4()
    {
        // ---- Areas
        Areas["04_intro"] = "a nightmare";
        Hotspots["04_intro/door"] = "dark stone archway"; // labelled "exit?" by the game
        Areas["04_darkPlace"] = "the Dark Place";
        Areas["04_tv"] = "the television";
        Areas["04_house"] = "Sal and Todd's house";
        Areas["04_house_toddsRoom"] = "Todd's room";
        Areas["04_house_Basement"] = "the basement";
        Areas["04_house_Backyard"] = "the backyard";
        Areas["04_house_Shed"] = "the shed";
        Areas["04_courtroom"] = "the courtroom";
        Areas["04_outside1"] = "outside the house";
        Areas["04_outside2"] = "a Nockfell street";
        Areas["04_outside3"] = "by Phelps Ministry";
        Areas["04_outside4"] = "outside Addison Apartments";
        Areas["04_outsideDark1"] = "outside the house, at night";
        Areas["04_outsideDark2"] = "a Nockfell street, at night";
        Areas["04_outsideDark3"] = "by Phelps Ministry, at night";
        Areas["04_outsideDark4"] = "outside Addison Apartments, at night";
        Areas["04_Fbr1"] = "Larry's apartment";
        Areas["04_Fbr1_dark"] = "Larry's apartment, at night";
        Areas["04_Fbr2"] = "the hidden apartment";
        Rooms["04_Fbr2/NavCam 1"] = "living room";
        Rooms["04_Fbr2/bathroomCam"] = "bathroom";
        Rooms["04_Fbr2/salsRoomCam"] = "bedroom 1";
        Rooms["04_Fbr2/dadsRoomCam"] = "bedroom 2";
        Areas["04_outBack"] = "behind the building";
        Areas["04_outBack_Dark"] = "behind the building, at night";
        Areas["04_treeHouse"] = "the treehouse";
        Areas["04_treeHouseDark"] = "the treehouse, at night";
        Areas["04_treeHouseEnd"] = "the treehouse";
        Areas["04_cult_Main"] = "the cult temple";
        Areas["04_cycleDate"] = "on the road";
        Areas["04_date"] = "by the lake";
        Areas["04_2_roof"] = "the roof";
        Areas["04_os_roof"] = "the roof";
        Areas["04_2_battle"] = "the Endless One";
        Areas["04_3_end"] = "the entrance hall";
        Areas["04_END"] = "the prison";

        // ---- Rooms
        Rooms["04_house/houseCam"] = "the downstairs";
        Rooms["04_house/salsCam"] = "Sal's room";
        Rooms["04_house/bathCam"] = "bathroom";
        Rooms["04_402/NavCam 1"] = "living room";
        Rooms["04_402/salsRoomCam"] = "dad's office";
        Rooms["04_402/dadsRoomCam"] = "dad and Lisa's room";
        Rooms["04_402/bathroomCam"] = "bathroom";
        Rooms["04_201/NavCam 1"] = "living room";
        Rooms["04_201/bbr1_Cam"] = "bedroom 1";
        Rooms["04_201/br2_Cam"] = "bedroom 2";
        Rooms["04_201/bathroomCam"] = "bathroom";
        Rooms["04_202/NavCam 1"] = "living room";
        Rooms["04_202/ToddsRoomCam"] = "Todd's old room";
        Rooms["04_202/bathroomCam"] = "bathroom";

        // ---- Hotspots
        Hotspots["04_darkPlace/bubHS"] = "Beelzebub";
        // The numbered doors have blank names; by position (collider centre), left to right.
        Hotspots["04_darkPlace/@-6"] = "door 5, boarded up";
        Hotspots["04_darkPlace/@1"] = "door 4";
        Hotspots["04_darkPlace/@8"] = "door 3";
        Hotspots["04_darkPlace/@15"] = "door 2";
        Hotspots["04_darkPlace/@22"] = "door 1";
        Hotspots["04_darkPlace/@45"] = "door 6";
        // The doors back down from each room.
        Hotspots["04_darkPlace/@41"] = "door back";
        Hotspots["04_darkPlace/@14"] = "door back";
        Hotspots["04_darkPlace/@27"] = "door back";
        Hotspots["04_darkPlace/@7"] = "door back";
        Hotspots["04_darkPlace/limbsHS"] = "Trapanrot, the figure of limbs";
        Hotspots["04_house/charger"] = "phone charger";
        Hotspots["04_house/SalsRoom"] = "Sal's room";
        Hotspots["04_house_toddsRoom/neilHS"] = "Neil";
        Hotspots["04_house_toddsRoom/@17"] = "Todd's note";
        Hotspots["04_house_Shed/workstation"] = "workstation";
        Hotspots["04_house_Shed/board"] = "corkboard";
        Hotspots["04_house_Shed/@9"] = "loose tape";
        Hotspots["04_102/tooth"] = "tooth";
        Hotspots["04_202/rayHS"] = "Ray";
        Hotspots["04_202/parentsHS"] = "Janis";
        Hotspots["04_203/knifeHS"] = "pocket knife";
        Hotspots["04_303/chugHS"] = "Chug and Maple";
        Hotspots["04_403/hermanHS"] = "Mr. Sanderson";
        Hotspots["04_404/cameraHS"] = "camera";
        Hotspots["04_os_501/hoboHS"] = "the shapeless man";
        Hotspots["04_os_roof/deadstoneHS"] = "deadstone";
        Hotspots["04_Fbr2/hatchHS"] = "hatch door";
        Hotspots["04_outBack_Dark/note"] = "note";
        Hotspots["04_outside4/addisonApts"] = "Addison Apartments";
        Hotspots["04_outsideDark4/addisonApts"] = "Addison Apartments";
        // Hotspots the game left without a label (their scripts' names were read before).
        Hotspots["04_house/@-17"] = "coffee pot";
        Hotspots["04_house/@1"] = "guitar";
        Hotspots["04_house/@-3"] = "door, leave Sal's room";
        Hotspots["04_house/@-22"] = "door, leave Larry's room";
        Hotspots["04_house/@3"] = "Larry's room";
        Hotspots["04_503/@16"] = "hole in the wall";
        Hotspots["04_503/@17"] = "hole in the wall";
        Hotspots["04_os_303/@15"] = "dark pony";
        Hotspots["04_os_F1/@14"] = "lighter";
        Hotspots["04_2_204/@12"] = "VHS tape";
        Hotspots["04_2_104/@19"] = "carrot";
    }
}
