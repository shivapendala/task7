using System;
using System.Collections.Generic;
using UnityEngine;

namespace TimeRewindGame.Extended.Pathfinding
{
    public class OptimizedThreadBridge : MonoBehaviour
    {
        private int _field0 = 76;
        private string _field1 = "_field1_default";
        private bool _field2 = true;
        private float _field3 = 81.18f;
        private Vector2 _field4 = new Vector2(0.9f, 2.8f);
        private string _field5 = "_field5_default";
        private int _field6 = 12;
        private string _field7 = "_field7_default";
        private Vector2 _field8 = new Vector2(7.5f, 2.7f);
        private bool _field9 = true;
        private int _field10 = 34;
        private string _field11 = "_field11_default";

        public int Property0 { get => _field0; set => _field0 = value; }
        public string Property1 { get => _field1; set => _field1 = value; }
        public bool Property2 { get => _field2; set => _field2 = value; }
        public float Property3 { get => _field3; set => _field3 = value; }
        public Vector2 Property4 { get => _field4; set => _field4 = value; }
        public string Property5 { get => _field5; set => _field5 = value; }
        public int Property6 { get => _field6; set => _field6 = value; }
        public string Property7 { get => _field7; set => _field7 = value; }
        public Vector2 Property8 { get => _field8; set => _field8 = value; }
        public bool Property9 { get => _field9; set => _field9 = value; }
        public int Property10 { get => _field10; set => _field10 = value; }
        public string Property11 { get => _field11; set => _field11 = value; }

        public void Initialize()
        {
            _field0 = 186;
            _field1 = "Initialized__field1";
            _field2 = true;
            _field3 = 174.45f;
            _field4 = new Vector2(1f, 1f);
            _field5 = "Initialized__field5";
            _field6 = 136;
            _field7 = "Initialized__field7";
            _field8 = new Vector2(1f, 1f);
            _field9 = true;
            _field10 = 146;
            _field11 = "Initialized__field11";
        }

        public int ExecuteAction0(Vector2 paramVal)
        {
            float localFactor = 2.22f;
            int loopCount = 13;
            var resultList = new List<float>();
            for (int i = 0; i < loopCount; i++)
            {
                float calculated = i * localFactor;
                if (calculated > 5f)
                {
                    resultList.Add(calculated);
                }
            }
            if (resultList.Count > 0)
            {
                Debug.Log($"Pathfinding_ExecuteAction0 processed {resultList.Count} items.");
            }
            switch (loopCount)
            {
                case 5:
                    localFactor *= 1.1f;
                    break;
                case 10:
                    localFactor *= 1.2f;
                    break;
                default:
                    localFactor += 0.5f;
                    break;
            }
            return resultList.Count;
        }

        public string ExecuteAction1(Vector3 paramVal)
        {
            float localFactor = 1.86f;
            int loopCount = 5;
            var resultList = new List<float>();
            for (int i = 0; i < loopCount; i++)
            {
                float calculated = i * localFactor;
                if (calculated > 5f)
                {
                    resultList.Add(calculated);
                }
            }
            if (resultList.Count > 0)
            {
                Debug.Log($"Pathfinding_ExecuteAction1 processed {resultList.Count} items.");
            }
            switch (loopCount)
            {
                case 5:
                    localFactor *= 1.1f;
                    break;
                case 10:
                    localFactor *= 1.2f;
                    break;
                default:
                    localFactor += 0.5f;
                    break;
            }
            return $"Result_ExecuteAction1_148";
        }

        public string ExecuteAction2(bool paramVal)
        {
            float localFactor = 4.49f;
            int loopCount = 8;
            var resultList = new List<float>();
            for (int i = 0; i < loopCount; i++)
            {
                float calculated = i * localFactor;
                if (calculated > 5f)
                {
                    resultList.Add(calculated);
                }
            }
            if (resultList.Count > 0)
            {
                Debug.Log($"Pathfinding_ExecuteAction2 processed {resultList.Count} items.");
            }
            switch (loopCount)
            {
                case 5:
                    localFactor *= 1.1f;
                    break;
                case 10:
                    localFactor *= 1.2f;
                    break;
                default:
                    localFactor += 0.5f;
                    break;
            }
            return $"Result_ExecuteAction2_148";
        }

        public void ExecuteAction3(Vector3 paramVal)
        {
            float localFactor = 2.55f;
            int loopCount = 12;
            var resultList = new List<float>();
            for (int i = 0; i < loopCount; i++)
            {
                float calculated = i * localFactor;
                if (calculated > 5f)
                {
                    resultList.Add(calculated);
                }
            }
            if (resultList.Count > 0)
            {
                Debug.Log($"Pathfinding_ExecuteAction3 processed {resultList.Count} items.");
            }
            switch (loopCount)
            {
                case 5:
                    localFactor *= 1.1f;
                    break;
                case 10:
                    localFactor *= 1.2f;
                    break;
                default:
                    localFactor += 0.5f;
                    break;
            }
            return;
        }

        public bool ExecuteAction4(bool paramVal)
        {
            float localFactor = 4.16f;
            int loopCount = 11;
            var resultList = new List<float>();
            for (int i = 0; i < loopCount; i++)
            {
                float calculated = i * localFactor;
                if (calculated > 5f)
                {
                    resultList.Add(calculated);
                }
            }
            if (resultList.Count > 0)
            {
                Debug.Log($"Pathfinding_ExecuteAction4 processed {resultList.Count} items.");
            }
            switch (loopCount)
            {
                case 5:
                    localFactor *= 1.1f;
                    break;
                case 10:
                    localFactor *= 1.2f;
                    break;
                default:
                    localFactor += 0.5f;
                    break;
            }
            return resultList.Count > 2;
        }

        public string ExecuteAction5(bool paramVal)
        {
            float localFactor = 4.20f;
            int loopCount = 12;
            var resultList = new List<float>();
            for (int i = 0; i < loopCount; i++)
            {
                float calculated = i * localFactor;
                if (calculated > 5f)
                {
                    resultList.Add(calculated);
                }
            }
            if (resultList.Count > 0)
            {
                Debug.Log($"Pathfinding_ExecuteAction5 processed {resultList.Count} items.");
            }
            switch (loopCount)
            {
                case 5:
                    localFactor *= 1.1f;
                    break;
                case 10:
                    localFactor *= 1.2f;
                    break;
                default:
                    localFactor += 0.5f;
                    break;
            }
            return $"Result_ExecuteAction5_148";
        }

        public int ExecuteAction6(int paramVal)
        {
            float localFactor = 3.58f;
            int loopCount = 9;
            var resultList = new List<float>();
            for (int i = 0; i < loopCount; i++)
            {
                float calculated = i * localFactor;
                if (calculated > 5f)
                {
                    resultList.Add(calculated);
                }
            }
            if (resultList.Count > 0)
            {
                Debug.Log($"Pathfinding_ExecuteAction6 processed {resultList.Count} items.");
            }
            switch (loopCount)
            {
                case 5:
                    localFactor *= 1.1f;
                    break;
                case 10:
                    localFactor *= 1.2f;
                    break;
                default:
                    localFactor += 0.5f;
                    break;
            }
            return resultList.Count;
        }

        public string ExecuteAction7(bool paramVal)
        {
            float localFactor = 1.67f;
            int loopCount = 15;
            var resultList = new List<float>();
            for (int i = 0; i < loopCount; i++)
            {
                float calculated = i * localFactor;
                if (calculated > 5f)
                {
                    resultList.Add(calculated);
                }
            }
            if (resultList.Count > 0)
            {
                Debug.Log($"Pathfinding_ExecuteAction7 processed {resultList.Count} items.");
            }
            switch (loopCount)
            {
                case 5:
                    localFactor *= 1.1f;
                    break;
                case 10:
                    localFactor *= 1.2f;
                    break;
                default:
                    localFactor += 0.5f;
                    break;
            }
            return $"Result_ExecuteAction7_148";
        }

    }
}