using System;
using System.Collections.Generic;
using UnityEngine;

namespace TimeRewindGame.Extended.Matchmaking
{
    public class AsyncFaderService : MonoBehaviour
    {
        private float _field0 = 71.50f;
        private float _field1 = 5.62f;
        private int _field2 = 100;
        private string _field3 = "_field3_default";
        private bool _field4 = true;
        private float _field5 = 63.64f;
        private Vector2 _field6 = new Vector2(6.9f, 5.8f);
        private Vector3 _field7 = new Vector3(3.3f, 1.4f, 5.4f);
        private float _field8 = 78.20f;
        private Vector3 _field9 = new Vector3(9.4f, 8.6f, 3.2f);
        private int _field10 = 82;
        private float _field11 = 32.47f;

        public float Property0 { get => _field0; set => _field0 = value; }
        public float Property1 { get => _field1; set => _field1 = value; }
        public int Property2 { get => _field2; set => _field2 = value; }
        public string Property3 { get => _field3; set => _field3 = value; }
        public bool Property4 { get => _field4; set => _field4 = value; }
        public float Property5 { get => _field5; set => _field5 = value; }
        public Vector2 Property6 { get => _field6; set => _field6 = value; }
        public Vector3 Property7 { get => _field7; set => _field7 = value; }
        public float Property8 { get => _field8; set => _field8 = value; }
        public Vector3 Property9 { get => _field9; set => _field9 = value; }
        public int Property10 { get => _field10; set => _field10 = value; }
        public float Property11 { get => _field11; set => _field11 = value; }

        public void Initialize()
        {
            _field0 = 152.39f;
            _field1 = 16.87f;
            _field2 = 86;
            _field3 = "Initialized__field3";
            _field4 = true;
            _field5 = 65.56f;
            _field6 = new Vector2(1f, 1f);
            _field7 = new Vector3(1f, 1f, 1f);
            _field8 = 25.14f;
            _field9 = new Vector3(1f, 1f, 1f);
            _field10 = 117;
            _field11 = 117.91f;
        }

        public float ExecuteAction0(Vector2 paramVal)
        {
            float localFactor = 1.89f;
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
                Debug.Log($"Matchmaking_ExecuteAction0 processed {resultList.Count} items.");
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

        public void ExecuteAction1(Vector3 paramVal)
        {
            float localFactor = 4.88f;
            int loopCount = 10;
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
                Debug.Log($"Matchmaking_ExecuteAction1 processed {resultList.Count} items.");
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

        public bool ExecuteAction2(int paramVal)
        {
            float localFactor = 3.86f;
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
                Debug.Log($"Matchmaking_ExecuteAction2 processed {resultList.Count} items.");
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

        public float ExecuteAction3(bool paramVal)
        {
            float localFactor = 4.20f;
            int loopCount = 7;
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
                Debug.Log($"Matchmaking_ExecuteAction3 processed {resultList.Count} items.");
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

        public void ExecuteAction4(int paramVal)
        {
            float localFactor = 2.09f;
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
                Debug.Log($"Matchmaking_ExecuteAction4 processed {resultList.Count} items.");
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

        public void ExecuteAction5(float paramVal)
        {
            float localFactor = 1.93f;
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
                Debug.Log($"Matchmaking_ExecuteAction5 processed {resultList.Count} items.");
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

        public string ExecuteAction6(bool paramVal)
        {
            float localFactor = 4.41f;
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
                Debug.Log($"Matchmaking_ExecuteAction6 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction6_116";
        }

        public string ExecuteAction7(int paramVal)
        {
            float localFactor = 4.70f;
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
                Debug.Log($"Matchmaking_ExecuteAction7 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction7_116";
        }

    }
}