using SampleMAUIProject.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SampleMAUIProject.Services;


public class DataStore
{
    public static List<Note> Notes { get; } = new();
}
