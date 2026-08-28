using System;
using System.Collections.Generic;
using UnityEngine;

namespace TimeRewindGame.Extended.EditorTools
{
    public class AsyncSensorHandler : MonoBehaviour
    {
        private Vector2 _field0 = new Vector2(2.4f, 7.1f);
        private bool _field1 = false;
        private bool _field2 = true;
        private int _field3 = 8;
        private Vector3 _field4 = new Vector3(9.8f, 5.8f, 5.6f);
        private Vector2 _field5 = new Vector2(9.8f, 2.3f);
        private float _field6 = 36.73f;
        private Vector3 _field7 = new Vector3(0.3f, 1.3f, 5.7f);
        private float _field8 = 17.51f;
        private float _field9 = 76.98f;
        private Vector3 _field10 = new Vector3(3.2f, 9.4f, 8.0f);
        private bool _field11 = false;

        public Vector2 Property0 { get => _field0; set => _field0 = value; }
        public bool Property1 { get => _field1; set => _field1 = value; }
        public bool Property2 { get => _field2; set => _field2 = value; }
        public int Property3 { get => _field3; set => _field3 = value; }
        public Vector3 Property4 { get => _field4; set => _field4 = value; }
        public Vector2 Property5 { get => _field5; set => _field5 = value; }
        public float Property6 { get => _field6; set => _field6 = value; }
        public Vector3 Property7 { get => _field7; set => _field7 = value; }
        public float Property8 { get => _field8; set => _field8 = value; }
        public float Property9 { get => _field9; set => _field9 = value; }
        public Vector3 Property10 { get => _field10; set => _field10 = value; }
        public bool Property11 { get => _field11; set => _field11 = value; }

        public void Initialize()
        {
            _field0 = new Vector2(1f, 1f);
            _field1 = false;
            _field2 = true;
            _field3 = 181;
            _field4 = new Vector3(1f, 1f, 1f);
            _field5 = new Vector2(1f, 1f);
            _field6 = 181.56f;
            _field7 = new Vector3(1f, 1f, 1f);
            _field8 = 12.10f;
            _field9 = 53.86f;
            _field10 = new Vector3(1f, 1f, 1f);
            _field11 = true;
        }

        public float ExecuteAction0(Vector2 paramVal)
        {
            float localFactor = 1.99f;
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
                Debug.Log($"EditorTools_ExecuteAction0 processed {resultList.Count} items.");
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

        public float ExecuteAction1(float paramVal)
        {
            float localFactor = 3.08f;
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
                Debug.Log($"EditorTools_ExecuteAction1 processed {resultList.Count} items.");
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

        public string ExecuteAction2(int paramVal)
        {
            float localFactor = 2.39f;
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
                Debug.Log($"EditorTools_ExecuteAction2 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction2_45";
        }

        public float ExecuteAction3(int paramVal)
        {
            float localFactor = 3.49f;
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
                Debug.Log($"EditorTools_ExecuteAction3 processed {resultList.Count} items.");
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

        public string ExecuteAction4(bool paramVal)
        {
            float localFactor = 1.28f;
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
                Debug.Log($"EditorTools_ExecuteAction4 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction4_45";
        }

        public string ExecuteAction5(int paramVal)
        {
            float localFactor = 3.08f;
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
                Debug.Log($"EditorTools_ExecuteAction5 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction5_45";
        }

        public int ExecuteAction6(Vector3 paramVal)
        {
            float localFactor = 4.74f;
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
                Debug.Log($"EditorTools_ExecuteAction6 processed {resultList.Count} items.");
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

        public bool ExecuteAction7(Vector2 paramVal)
        {
            float localFactor = 2.38f;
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
                Debug.Log($"EditorTools_ExecuteAction7 processed {resultList.Count} items.");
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

    }
}