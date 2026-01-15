using System;
using System.Net.NetworkInformation;

namespace Task_3;

public class Date
{
    private int _day;
    private int _month;
    private int _year;
    public int Day;
    public int Month;
    public int Year;

    public Date(){}

    public Date(int day)
    {
        _day = day;
        Day = day;
    }

    public Date(int day,int month)
    {
        _day = day;
        Day = day;
        _month = month;
        Month = month;
    }

    public Date(int day,int month,int year)
    {
        _day = day;
        Day = day;
        _month = month;
        Month = month;
        _year = year;
        Year = year;
    }

    public void SetDate(int day,int month,int year)
    {
        _day = day;
        Day = day;
        _month = month;
        Month = month;
        _year = year;
        Year = year;
    }

    public int GetDay()
    {
        return _day;
    }

    public int GetMonth()
    {
        return _month;
    }

    public int GetYear()
    {
        return _year;
    }

    public string ToString()
    {
        return $"{_day}/{_month}/{_year}";
    }
}
