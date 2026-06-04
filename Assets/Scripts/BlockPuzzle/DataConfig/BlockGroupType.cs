namespace BlockPuzzle.Config
{
    public enum BlockTagType
    {
        BTT_Normal = 0,
        BTT_PinUp,  //钉住不能移动
    }

    public enum BlockGroupType
    {
        One       = 0,
        Two       = 1,
        Three     = 2,
        L         = 3,
        ReverseL  = 4,
        ShortL    = 5,
        Plus      = 6,
        ShortT    = 7,
        Z         = 8,
        ReverseZ  = 9,
        U         = 10,
        C         = 11,
        Piece_End = C + 1,

        #region 矩形块
        TwoSquare = 500, //2x2矩形
        Rect_2_3  = 501, //2x3的矩形
        Rect_3_3 = 502, //3x3的矩形
        Rect_End = Rect_3_3 + 1,
        #endregion





        Rect_2_3_1 = 21, //2x3x1的矩形
        Rect_3_2_1_R = 22, //2x3x1 reverse的矩形


        //---解压关新增
        One_4  = 100,
        One_5  = 101,
        One_8  = 102,
        One_10 = 103,
        L_3    = 104,
        L_4    = 105,
        L_5    = 106,
        L_6    = 107,
        L_7    = 108,
        L_8    = 109,
        L_9    = 110,
        L_10   = 111,
        L_11   = 112,
        L_12   = 113,
        L_13   = 114,

        U_3_5   = 115,
        U_4_7   = 116,
        U_5_9   = 117,
        U_6_11  = 118,
        U_7_13  = 119,
        U_8_15  = 120,
        U_9_17  = 121,
        U_10_19 = 122,
    }
}