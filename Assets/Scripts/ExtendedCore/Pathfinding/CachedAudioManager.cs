using System;
using System.Collections.Generic;
using UnityEngine;

namespace TimeRewindGame.Extended.Pathfinding
{
    public class CachedAudioManager : MonoBehaviour
    {
        private bool _field0 = false;
        private string _field1 = "_field1_default";
        private float _field2 = 40.47f;
        private Vector2 _field3 = new Vector2(6.9f, 2.3f);
        private int _field4 = 16;
        private string _field5 = "_field5_default";
        private float _field6 = 51.71f;
        private string _field7 = "_field7_default";
        private bool _field8 = true;
        private Vector2 _field9 = new Vector2(9.7f, 8.1f);
        private string _field10 = "_field10_default";
        private Vector2 _field11 = new Vector2(6.7f, 1.9f);

        public bool Property0 { get => _field0; set => _field0 = value; }
        public string Property1 { get => _field1; set => _field1 = value; }
        public float Property2 { get => _field2; set => _field2 = value; }
        public Vector2 Property3 { get => _field3; set => _field3 = value; }
        public int Property4 { get => _field4; set => _field4 = value; }
        public string Property5 { get => _field5; set => _field5 = value; }
        public float Property6 { get => _field6; set => _field6 = value; }
        public string Property7 { get => _field7; set => _field7 = value; }
        public bool Property8 { get => _field8; set => _field8 = value; }
        public Vector2 Property9 { get => _field9; set => _field9 = value; }
        public string Property10 { get => _field10; set => _field10 = value; }
        public Vector2 Property11 { get => _field11; set => _field11 = value; }

        public void Initialize()
        {
            _field0 = false;
            _field1 = "Initialized__field1";
            _field2 = 61.59f;
            _field3 = new Vector2(1f, 1f);
            _field4 = 162;
            _field5 = "Initialized__field5";
            _field6 = 61.44f;
            _field7 = "Initialized__field7";
            _field8 = true;
            _field9 = new Vector2(1f, 1f);
            _field10 = "Initialized__field10";
            _field11 = new Vector2(1f, 1f);
        }

        public float ExecuteAction0(float paramVal)
        {
            float localFactor = 3.82f;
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
            return localFactor * 2.5f;
        }

        public string ExecuteAction1(float paramVal)
        {
            float localFactor = 2.84f;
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
            return $"Result_ExecuteAction1_15";
        }

        public int ExecuteAction2(Vector3 paramVal)
        {
            float localFactor = 1.71f;
            int loopCount = 6;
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
            return resultList.Count;
        }

        public bool ExecuteAction3(bool paramVal)
        {
            float localFactor = 2.26f;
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
            return resultList.Count > 2;
        }

        public void ExecuteAction4(bool paramVal)
        {
            float localFactor = 2.12f;
            int loopCount = 6;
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
            return;
        }

        public void ExecuteAction5(Vector2 paramVal)
        {
            float localFactor = 2.22f;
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
            return;
        }

        public int ExecuteAction6(float paramVal)
        {
            float localFactor = 2.86f;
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

        public string ExecuteAction7(int paramVal)
        {
            float localFactor = 3.21f;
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
            return $"Result_ExecuteAction7_15";
        }

    }
}