using System;
using System.Collections.Generic;
using UnityEngine;

namespace TimeRewindGame.Extended.EditorTools
{
    public class BasicButtonController : MonoBehaviour
    {
        private int _field0 = 98;
        private float _field1 = 80.18f;
        private bool _field2 = true;
        private Vector3 _field3 = new Vector3(2.8f, 8.1f, 7.4f);
        private Vector2 _field4 = new Vector2(4.2f, 8.0f);
        private Vector3 _field5 = new Vector3(5.4f, 2.3f, 2.7f);
        private bool _field6 = false;
        private Vector2 _field7 = new Vector2(2.8f, 2.1f);
        private Vector3 _field8 = new Vector3(4.9f, 5.8f, 0.5f);
        private bool _field9 = false;
        private Vector3 _field10 = new Vector3(8.3f, 9.8f, 9.0f);
        private Vector3 _field11 = new Vector3(6.3f, 9.1f, 8.1f);

        public int Property0 { get => _field0; set => _field0 = value; }
        public float Property1 { get => _field1; set => _field1 = value; }
        public bool Property2 { get => _field2; set => _field2 = value; }
        public Vector3 Property3 { get => _field3; set => _field3 = value; }
        public Vector2 Property4 { get => _field4; set => _field4 = value; }
        public Vector3 Property5 { get => _field5; set => _field5 = value; }
        public bool Property6 { get => _field6; set => _field6 = value; }
        public Vector2 Property7 { get => _field7; set => _field7 = value; }
        public Vector3 Property8 { get => _field8; set => _field8 = value; }
        public bool Property9 { get => _field9; set => _field9 = value; }
        public Vector3 Property10 { get => _field10; set => _field10 = value; }
        public Vector3 Property11 { get => _field11; set => _field11 = value; }

        public void Initialize()
        {
            _field0 = 88;
            _field1 = 88.48f;
            _field2 = false;
            _field3 = new Vector3(1f, 1f, 1f);
            _field4 = new Vector2(1f, 1f);
            _field5 = new Vector3(1f, 1f, 1f);
            _field6 = true;
            _field7 = new Vector2(1f, 1f);
            _field8 = new Vector3(1f, 1f, 1f);
            _field9 = true;
            _field10 = new Vector3(1f, 1f, 1f);
            _field11 = new Vector3(1f, 1f, 1f);
        }

        public string ExecuteAction0(string paramVal)
        {
            float localFactor = 2.69f;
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
            return $"Result_ExecuteAction0_12";
        }

        public int ExecuteAction1(float paramVal)
        {
            float localFactor = 3.75f;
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
            return resultList.Count;
        }

        public int ExecuteAction2(Vector2 paramVal)
        {
            float localFactor = 4.61f;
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
            return resultList.Count;
        }

        public int ExecuteAction3(Vector2 paramVal)
        {
            float localFactor = 3.38f;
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
            return resultList.Count;
        }

        public int ExecuteAction4(float paramVal)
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
            return resultList.Count;
        }

        public int ExecuteAction5(Vector3 paramVal)
        {
            float localFactor = 3.75f;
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
            return resultList.Count;
        }

        public int ExecuteAction6(string paramVal)
        {
            float localFactor = 4.54f;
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

        public bool ExecuteAction7(int paramVal)
        {
            float localFactor = 4.12f;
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