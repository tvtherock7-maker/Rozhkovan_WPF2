using System;
using System.Globalization;

namespace Rozhkovan.Calculatorbib
{
    public class Calculator
    {
            private string _expression;
            private int _pos;

            /// <summary>
            /// Основной метод вычисления выражения
            /// </summary>
            /// <param name="expression">строка с выражением</param>
            /// <returns>числовой результат</returns>
            public double Calculate(string expression)
            {
                if (string.IsNullOrWhiteSpace(expression))
                    throw new ArgumentException("Выражение не может быть пустым.");

                _expression = expression.Replace(" ", "");
                _pos = 0;

                double result = ParseExpression();

                if (_pos < _expression.Length)
                    throw new Exception("Некорректное выражение");

                return result;
            }

            private double ParseExpression()
            {
                double x = ParseTerm();

                while (_pos < _expression.Length)
                {
                    char op = _expression[_pos];
                    if (op != '+' && op != '-')
                        break;
                    _pos++;
                    double y = ParseTerm();
                    if (op == '+') x += y;
                    else x -= y;
                }
                return x;
            }

            private double ParseTerm()
            {
                double x = ParseFactor();

                while (_pos < _expression.Length)
                {
                    char op = _expression[_pos];
                    if (op != '*' && op != '/')
                        break;
                    _pos++;
                    double y = ParseFactor();
                    if (op == '*') x *= y;
                    else
                    {
                        if (y == 0) throw new DivideByZeroException();
                        x /= y;
                    }
                }
                return x;
            }

            private double ParseFactor()
            {
                double x = ParsePrimary();

                while (_pos < _expression.Length)
                {
                    if (_expression[_pos] == '^')
                    {
                        _pos++;
                        double exponent = ParseFactor();
                        x = Math.Pow(x, exponent);
                    }
                    else
                    {
                        break;
                    }
                }
                return x;
            }

        private double ParsePrimary()
        {
            if (_pos >= _expression.Length)
                throw new Exception("Недопустимое выражение");

            // 🆕 Обработка унарного минуса и плюса
            if (_expression[_pos] == '-')
            {
                _pos++;
                return -ParsePrimary();  // рекурсивно вычисляем операнд
            }
            if (_expression[_pos] == '+')
            {
                _pos++;
                return ParsePrimary();
            }

            if (_expression[_pos] == '(')
            {
                _pos++;
                double x = ParseExpression();
                if (_pos >= _expression.Length || _expression[_pos] != ')')
                    throw new Exception("Отсутствует закрывающая скобка");
                _pos++;
                return x;
            }
            else
            {
                return ParseNumber();
            }
        }

        private double ParseNumber()
            {
                int start = _pos;
                bool decimalPointFound = false;

                while (_pos < _expression.Length &&
                       (char.IsDigit(_expression[_pos]) || _expression[_pos] == '.'))
                {
                    if (_expression[_pos] == '.')
                    {
                        if (decimalPointFound)
                            throw new Exception("Некорректное число с несколькими точками.");
                        decimalPointFound = true;
                    }
                    _pos++;
                }

                if (start == _pos)
                    throw new Exception($"Ожидалось число в позиции {_pos + 1}");

                string s = _expression.Substring(start, _pos - start);
                if (!double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out double val))
                    throw new Exception($"Некорректное число '{s}'");

                return val;
            }
        }
    }