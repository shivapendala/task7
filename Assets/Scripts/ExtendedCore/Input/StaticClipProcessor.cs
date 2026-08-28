using System;
using System.Collections.Generic;
using UnityEngine;

namespace TimeRewindGame.Extended.Input
{
    public class StaticClipProcessor : MonoBehaviour
    {
        private string _field0 = "_field0_default";
        private Vector3 _field1 = new Vector3(6.9f, 7.4f, 5.5f);
        private float _field2 = 59.36f;
        private int _field3 = 39;
        private bool _field4 = true;
        private bool _field5 = false;
        private Vector3 _field6 = new Vector3(9.5f, 8.2f, 2.5f);
        private int _field7 = 25;
        private bool _field8 = true;
        private bool _field9 = false;
        private int _field10 = 93;
        private float _field11 = 25.72f;

        public string Property0 { get => _field0; set => _field0 = value; }
        public Vector3 Property1 { get => _field1; set => _field1 = value; }
        public float Property2 { get => _field2; set => _field2 = value; }
        public int Property3 { get => _field3; set => _field3 = value; }
        public bool Property4 { get => _field4; set => _field4 = value; }
        public bool Property5 { get => _field5; set => _field5 = value; }
        public Vector3 Property6 { get => _field6; set => _field6 = value; }
        public int Property7 { get => _field7; set => _field7 = value; }
        public bool Property8 { get => _field8; set => _field8 = value; }
        public bool Property9 { get => _field9; set => _field9 = value; }
        public int Property10 { get => _field10; set => _field10 = value; }
        public float Property11 { get => _field11; set => _field11 = value; }

        public void Initialize()
        {
            _field0 = "Initialized__field0";
            _field1 = new Vector3(1f, 1f, 1f);
            _field2 = 171.61f;
            _field3 = 14;
            _field4 = false;
            _field5 = false;
            _field6 = new Vector3(1f, 1f, 1f);
            _field7 = 108;
            _field8 = false;
            _field9 = true;
            _field10 = 97;
            _field11 = 173.55f;
        }

        public void ExecuteAction0(int paramVal)
        {
            float localFactor = 4.51f;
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
                Debug.Log($"Input_ExecuteAction0 processed {resultList.Count} items.");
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

        public bool ExecuteAction1(float paramVal)
        {
            float localFactor = 1.15f;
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
                Debug.Log($"Input_ExecuteAction1 processed {resultList.Count} items.");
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

        public string ExecuteAction2(bool paramVal)
        {
            float localFactor = 4.84f;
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
                Debug.Log($"Input_ExecuteAction2 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction2_48";
        }

        public float ExecuteAction3(float paramVal)
        {
            float localFactor = 3.13f;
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
                Debug.Log($"Input_ExecuteAction3 processed {resultList.Count} items.");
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

        public string ExecuteAction4(int paramVal)
        {
            float localFactor = 4.71f;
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
                Debug.Log($"Input_ExecuteAction4 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction4_48";
        }

        public float ExecuteAction5(string paramVal)
        {
            float localFactor = 4.03f;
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
                Debug.Log($"Input_ExecuteAction5 processed {resultList.Count} items.");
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

        public int ExecuteAction6(bool paramVal)
        {
            float localFactor = 2.39f;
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
                Debug.Log($"Input_ExecuteAction6 processed {resultList.Count} items.");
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

        public int ExecuteAction7(Vector3 paramVal)
        {
            float localFactor = 4.96f;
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
                Debug.Log($"Input_ExecuteAction7 processed {resultList.Count} items.");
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

    }
}