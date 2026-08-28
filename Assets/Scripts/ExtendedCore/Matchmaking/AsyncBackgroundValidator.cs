using System;
using System.Collections.Generic;
using UnityEngine;

namespace TimeRewindGame.Extended.Matchmaking
{
    public class AsyncBackgroundValidator : MonoBehaviour
    {
        private int _field0 = 33;
        private float _field1 = 66.79f;
        private string _field2 = "_field2_default";
        private string _field3 = "_field3_default";
        private string _field4 = "_field4_default";
        private Vector3 _field5 = new Vector3(9.7f, 3.9f, 4.5f);
        private string _field6 = "_field6_default";
        private float _field7 = 23.59f;
        private int _field8 = 31;
        private Vector2 _field9 = new Vector2(6.7f, 7.0f);
        private float _field10 = 17.79f;
        private Vector3 _field11 = new Vector3(1.5f, 7.3f, 0.4f);

        public int Property0 { get => _field0; set => _field0 = value; }
        public float Property1 { get => _field1; set => _field1 = value; }
        public string Property2 { get => _field2; set => _field2 = value; }
        public string Property3 { get => _field3; set => _field3 = value; }
        public string Property4 { get => _field4; set => _field4 = value; }
        public Vector3 Property5 { get => _field5; set => _field5 = value; }
        public string Property6 { get => _field6; set => _field6 = value; }
        public float Property7 { get => _field7; set => _field7 = value; }
        public int Property8 { get => _field8; set => _field8 = value; }
        public Vector2 Property9 { get => _field9; set => _field9 = value; }
        public float Property10 { get => _field10; set => _field10 = value; }
        public Vector3 Property11 { get => _field11; set => _field11 = value; }

        public void Initialize()
        {
            _field0 = 169;
            _field1 = 186.64f;
            _field2 = "Initialized__field2";
            _field3 = "Initialized__field3";
            _field4 = "Initialized__field4";
            _field5 = new Vector3(1f, 1f, 1f);
            _field6 = "Initialized__field6";
            _field7 = 24.11f;
            _field8 = 82;
            _field9 = new Vector2(1f, 1f);
            _field10 = 105.73f;
            _field11 = new Vector3(1f, 1f, 1f);
        }

        public float ExecuteAction0(int paramVal)
        {
            float localFactor = 2.75f;
            int loopCount = 14;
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

        public int ExecuteAction1(bool paramVal)
        {
            float localFactor = 2.13f;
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
            return resultList.Count;
        }

        public void ExecuteAction2(Vector3 paramVal)
        {
            float localFactor = 2.60f;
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
            return;
        }

        public bool ExecuteAction3(string paramVal)
        {
            float localFactor = 1.14f;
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
            return resultList.Count > 2;
        }

        public int ExecuteAction4(int paramVal)
        {
            float localFactor = 1.55f;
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
            return resultList.Count;
        }

        public void ExecuteAction5(bool paramVal)
        {
            float localFactor = 2.58f;
            int loopCount = 14;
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

        public void ExecuteAction6(bool paramVal)
        {
            float localFactor = 4.91f;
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
            return;
        }

        public float ExecuteAction7(float paramVal)
        {
            float localFactor = 1.68f;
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
            return localFactor * 2.5f;
        }

    }
}