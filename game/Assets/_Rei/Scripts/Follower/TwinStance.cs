using UnityEngine;

namespace Rei
{
    /// <summary>
    /// The quiet ways it stands in the cave. Its likenesses stand in the same ways, so nobody can tell the real one from them by how it stands.
    /// Signs like in ToyPose: around x plus leans forward and swings a limb back, around z plus tips the head to its left.
    /// </summary>
    public static class TwinStance
    {
        public const int Straight = 0, Tilted = 1, Asks = 2, Leans = 3;
        /// <summary>The real one stands in the middle of the way, and there is no wall to lean on.</summary>
        public const int Free = 3;

        /// <summary>Writes the pose and gives back how the whole body is turned. side: 1 or -1.</summary>
        public static Quaternion Set(ToyPose stance, int pick, float side)
        {
            stance.Clear();
            Bone arm = side > 0f ? Bone.ArmR : Bone.ArmL, hand = side > 0f ? Bone.HandR : Bone.HandL;
            switch (pick)
            {
                case Straight: // it only stands there, and its head hangs a little
                    stance.Turn(Bone.Head, 9f, 0f, side * 7f); stance.Turn(Bone.ArmL, 7f, 0f, -2f); stance.Turn(Bone.ArmR, 7f, 0f, 2f);
                    return Quaternion.identity;
                case Tilted: // the head lies on its shoulder, like on a broken doll
                    stance.Turn(Bone.Head, 0f, 0f, side * 58f); stance.Turn(Bone.Chest, 0f, 0f, -side * 6f); stance.Turn(Bone.ArmL, 8f, 0f, 0f); stance.Turn(Bone.ArmR, 8f, 0f, 0f);
                    return Quaternion.identity;
                case Asks: // half a step, one arm a little raised, as if it wanted to ask something
                    stance.Turn(Bone.LegL, -side * 14f, 0f, 0f); stance.Turn(Bone.LegR, side * 9f, 0f, 0f); stance.Turn(arm, -38f, 0f, side * 9f); stance.Turn(hand, -24f, 0f, 0f); stance.Turn(Bone.Head, 8f, 0f, -side * 18f);
                    return Quaternion.identity;
                default: // it leans on a wall with one shoulder, and its head has fallen the other way
                    stance.Turn(Bone.Chest, 0f, 0f, -side * 5f); stance.Turn(Bone.Head, 12f, 0f, -side * 26f); stance.Turn(Bone.LegL, 0f, 0f, side * 7f); stance.Turn(Bone.LegR, 0f, 0f, side * 7f);
                    stance.Turn(Bone.ArmL, 5f, 0f, 0f); stance.Turn(Bone.ArmR, 5f, 0f, 0f);
                    return Quaternion.Euler(0f, 0f, -side * 9f);
            }
        }
    }
}
