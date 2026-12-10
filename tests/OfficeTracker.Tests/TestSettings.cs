using OfficeTracker.Domain;

namespace OfficeTracker.Tests;

/// <summary>
/// Settings the tests were written against: the default policy, tracked from 16 November 2026.
/// </summary>
internal static class TestSettings
{
    public static readonly DateOnly TrackingStart = new(2026, 11, 16);

    public static TrackerSettings Create() => new() { TrackingStartDate = TrackingStart };
}
