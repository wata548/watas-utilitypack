using UnityEngine;
using System;

namespace Extension {
    public static class ExVector {
        #region Operator

        public static Vector3 Map(this Vector3 pLhs, Func<float, float> pFunc) =>
            new(pFunc(pLhs.x), pFunc(pLhs.y), pFunc(pLhs.z));
        public static Vector2 Map(this Vector2 pLhs, Func<float, float> pFunc) =>
            new(pFunc(pLhs.x), pFunc(pLhs.y));
        public static Vector3Int Map(this Vector3Int pLhs, Func<int, int> pFunc) =>
            new(pFunc(pLhs.x), pFunc(pLhs.y), pFunc(pLhs.z));
        public static Vector2Int Map(this Vector2Int pLhs, Func<int, int> pFunc) =>
            new(pFunc(pLhs.x), pFunc(pLhs.y));
        
        //Default operators
        public static Vector2 Multiple(this Vector2Int pLhs, float pRhs) =>
            new(pLhs.x * pRhs, pLhs.y * pRhs);
        public static Vector3 Multiple(this Vector3 pLhs, Vector3 pRhs) =>
            new(pLhs.x * pRhs.x, pLhs.y * pRhs.y, pLhs.z * pRhs.z);
        public static Vector3Int Multiple(this Vector3Int pLhs, Vector3Int pRhs) =>
            new(pLhs.x * pRhs.x, pLhs.y * pRhs.y, pLhs.z * pRhs.z);
        public static Vector2 Divide(this Vector2Int pLhs, float pRhs) =>
            new(pLhs.x / pRhs, pLhs.y / pRhs);
        public static Vector3 Divide(this Vector3 pLhs, Vector3 pRhs) =>
            new(pLhs.x / pRhs.x, pLhs.y / pRhs.y, pLhs.z / pRhs.z);
        
        //cross and dot operators
        public static float Cross(this Vector2 pLhs, Vector2 pRhs) => 
            pLhs.x * pRhs.y - pLhs.y * pRhs.x;
        public static float Cross(this Vector2 pLhs, Vector2Int pRhs) => 
            pLhs.x * pRhs.y - pLhs.y * pRhs.x;
        public static int Cross(this Vector2Int pLhs, Vector2Int pRhs) => 
            pLhs.x * pRhs.y - pLhs.y * pRhs.x;
        public static float Dot(this Vector2 pLhs, Vector2 pRhs) => 
            pLhs.x * pRhs.x + pLhs.y * pRhs.y;
        public static float Dot(this Vector2 pLhs, Vector2Int pRhs) => 
            pLhs.x * pRhs.x + pLhs.y * pRhs.y;
        public static int Dot(this Vector2Int pLhs, Vector2Int pRhs) => 
            pLhs.x * pRhs.x + pLhs.y * pRhs.y;

        public static Vector3 Cross(this Vector3 pLhs, Vector3 pRhs) =>
            new(pLhs.y * pRhs.z - pLhs.z * pRhs.y,
                pLhs.z * pRhs.x - pLhs.x * pRhs.z,
                pLhs.x * pRhs.y - pLhs.y * pRhs.x);
        public static Vector3 Cross(this Vector3 pLhs, Vector3Int pRhs) => 
            new(pLhs.y * pRhs.z - pLhs.z * pRhs.y,
                pLhs.z * pRhs.x - pLhs.x * pRhs.z,
                pLhs.x * pRhs.y - pLhs.y * pRhs.x);
        public static Vector3Int Cross(this Vector3Int pLhs, Vector3Int pRhs) => 
            new(pLhs.y * pRhs.z - pLhs.z * pRhs.y,
                pLhs.z * pRhs.x - pLhs.x * pRhs.z,
                pLhs.x * pRhs.y - pLhs.y * pRhs.x);
        public static float Dot(this Vector3 pLhs, Vector3 pRhs) => 
            pLhs.x * pRhs.x + pLhs.y * pRhs.y + pLhs.z * pRhs.z;
         public static float Dot(this Vector3 pLhs, Vector3Int pRhs) => 
             pLhs.x * pRhs.x + pLhs.y * pRhs.y + pLhs.z * pRhs.z;
        public static int Dot(this Vector3Int pLhs, Vector3Int pRhs) => 
            pLhs.x * pRhs.x + pLhs.y * pRhs.y + pLhs.z * pRhs.z;
                
        #endregion
            
        #region Transform
        public static Vector3 ToVec3(this Vector2 pLhs, float pZ = 0) => new(pLhs.x, pLhs.y, pZ);
        public static Vector3 ToVec3(this Vector2Int pLhs, float pZ = 0) => new(pLhs.x, pLhs.y, pZ);
        public static Vector2 ToVec2(this Vector3 pLhs) => new(pLhs.x, pLhs.y);
        public static Vector2 ToVec2(this Vector3Int pLhs) => new(pLhs.x, pLhs.y);
        #endregion

        #region Swap
        public static Vector2 SwapXY(this Vector2 pLhs) => new(pLhs.y, pLhs.x);
        public static Vector2Int SwapXY(this Vector2Int pLhs) => new(pLhs.y, pLhs.x);
        public static Vector3 SwapXY(this Vector3 pLhs) => new(pLhs.y, pLhs.x, pLhs.z);
        public static Vector3Int SwapXY(this Vector3Int pLhs) => new(pLhs.y, pLhs.x, pLhs.z);
        public static Vector3 SwapXZ(this Vector3 pLhs) => new(pLhs.z, pLhs.y, pLhs.x);
        public static Vector3Int SwapXZ(this Vector3Int pLhs) => new(pLhs.z, pLhs.y, pLhs.x);
        public static Vector3 SwapYZ(this Vector3 pLhs) => new(pLhs.x, pLhs.z, pLhs.y);
        public static Vector3Int SwapYZ(this Vector3Int pLhs) => new(pLhs.x, pLhs.z, pLhs.y);
        #endregion
    }
}