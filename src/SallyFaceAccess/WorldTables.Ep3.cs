namespace SallyFaceAccess;

/// <summary>Episode 3 names.</summary>
internal static partial class WorldTables
{
    static partial void Episode3()
    {
        // ---- Areas
        Areas["03_intro"] = "the White Room";
        Areas["03_intro2"] = "the White Room";
        Areas["03_intro3"] = "a press interview";
        Areas["03_doodles"] = "the doodle world";
        Areas["03_schoolPackertonIntro"] = "Nockfell High School";
        Areas["03_schoolCafeteriaIntro"] = "the school cafeteria";
        Areas["03_schoolCafeteria"] = "the school cafeteria";
        Areas["03_schoolHall"] = "the school hallway";
        Areas["03_schoolBathroomBoys"] = "the boys' bathroom";
        Areas["03_schoolPackerton"] = "Mrs. Packerton's classroom";
        Areas["03_schoolScienceLab"] = "the science lab";
        Areas["03_schoolCourtyard"] = "the school courtyard";
        Areas["03_201"] = "apartment 201";
        Areas["03_102"] = "apartment 102";
        Areas["03_202"] = "apartment 202";
        Areas["03_204"] = "apartment 204";
        Areas["03_302"] = "apartment 302";
        Areas["03_304"] = "apartment 304";
        Areas["03_401"] = "apartment 401";
        Areas["03_402"] = "apartment 402";
        Areas["03_403"] = "apartment 403";
        Areas["03_501"] = "apartment 501";
        Areas["03_502"] = "apartment 502";
        Areas["03_504"] = "apartment 504";
        Areas["03_Fbr1"] = "Larry's apartment";
        Areas["03_Fbr2"] = "the hidden apartment";
        // Its cameras are copies of Sal's apartment's, named after Sal's and his dad's rooms.
        Rooms["03_Fbr2/NavCam 1"] = "living room";
        Rooms["03_Fbr2/bathroomCam"] = "bathroom";
        Rooms["03_Fbr2/salsRoomCam"] = "bedroom 1";
        Rooms["03_Fbr2/dadsRoomCam"] = "bedroom 2";
        Areas["03_clumpy"] = "Clumpy, the game";

        // ---- Rooms
        Rooms["03_201/NavCam 1"] = "living room";
        Rooms["03_201/bathroomCam"] = "bathroom";
        Rooms["03_201/bbr1_Cam"] = "bedroom 1";
        Rooms["03_201/br2_Cam"] = "bedroom 2";
        Rooms["03_402/NavCam 1"] = "living room";
        Rooms["03_402/salsRoomCam"] = "Sal's room";
        Rooms["03_402/dadsRoomCam"] = "dad's room";
        Rooms["03_402/bathroomCam"] = "bathroom";
        Rooms["03_202/NavCam 1"] = "living room";
        Rooms["03_202/ToddsRoomCam"] = "Todd's room";
        Rooms["03_202/bathroomCam"] = "bathroom";
        Rooms["03_504/NavCam 1"] = "living room";
        Rooms["03_504/bathroomCam"] = "bathroom";

        // ---- Hotspots
        Hotspots["03_schoolHall/Lockers_Larry"] = "Larry's locker";
        Hotspots["03_schoolHall/Lockers_Todd"] = "Todd's locker";
        Hotspots["03_schoolHall/Lockers_Sal"] = "Sal's locker";
        Hotspots["03_schoolHall/exit"] = "front entrance";
        Hotspots["03_schoolCafeteria/talkToKim"] = "Kim, the lunch lady";
        Hotspots["03_schoolCafeteria/friendsHS"] = "Maple and Chug";
        Hotspots["03_schoolCafeteria/travisTalkHS"] = "Travis";
        Hotspots["03_schoolPackerton/@11"] = "paper clip";
        Hotspots["03_schoolCourtyard/@1"] = "tree";
        Hotspots["03_schoolCourtyard/ballHS"] = "tennis ball";
        Hotspots["03_schoolScienceLab/toddTalk"] = "Todd";
        Hotspots["03_schoolBathroomBoys/noteHS"] = "note";
        Hotspots["03_201/Mr. PackertonHS"] = "Mr. Packerton";
        Hotspots["03_cult_Main/@-41"] = "glass bulb"; // unnamed in the game; the left spire's missing bulb
        Hotspots["03_cult_Main/pullL"] = "left lever";
        Hotspots["03_cult_Main/pullR"] = "right lever";
        Hotspots["03_cult_Main/hallDoorL"] = "left hall door";
        Hotspots["03_cult_Main/hallDoorR"] = "right hall door";
        Hotspots["03_cult_L2/doorHS"] = "gate";
        Hotspots["03_cult_S2/doorHS"] = "gate";
        Hotspots["03_cult_Final/insert"] = "hex keyhole";
        Hotspots["03_cult_Final/pullL"] = "lever";
        Hotspots["03_201/freezer _BR2"] = "chest freezer";
        Hotspots["03_202/@35"] = "Bob the fish";
        Hotspots["03_202/toddHS"] = "Todd";
        Hotspots["03_202/parentsHS"] = "Todd's parents";
        Hotspots["03_401/@7"] = "space poster";
        Hotspots["03_401/RobTalk"] = "Robert";
        Hotspots["03_402/@7"] = "guitar";
        Hotspots["03_402/dadsComp"] = "dad's computer";
        Hotspots["03_402/fridgeNote"] = "note on the fridge";
        Hotspots["03_504/@8"] = "Ouija board";
        Hotspots["03_504/@-23"] = "necklace on the towel rail";
        Hotspots["03_doodles/talkTriGuy"] = "triangle-headed doodle";
        Hotspots["03_doodles/talkSquareHS"] = "square-headed doodle";
        Hotspots["03_doodles/keeperHS"] = "the keeper";
        Hotspots["03_doodles/monsterHS"] = "scribbled monster";
        Hotspots["03_doodles/fortune"] = "paper fortune teller";
        Hotspots["03_Fbr1/@33"] = "blank canvas";
        // The White Room: each sign has an up lever (left) and a down lever.
        Hotspots["03_intro/@-40"] = "lever, sign 1 up";
        Hotspots["03_intro/@-34"] = "lever, sign 1 down";
        Hotspots["03_intro/@-80"] = "lever, sign 2 up";
        Hotspots["03_intro/@-74"] = "lever, sign 2 down";
        Hotspots["03_intro/@-128"] = "lever, sign 3 up";
        Hotspots["03_intro/@-123"] = "lever, sign 3 down";
        Hotspots["03_intro/@-178"] = "lever, sign 4 up";
        Hotspots["03_intro/@-173"] = "lever, sign 4 down";
        Hotspots["03_intro/openDoor"] = "door";
    }
}
