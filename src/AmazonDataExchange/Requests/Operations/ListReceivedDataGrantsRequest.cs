using System.Collections.Generic;

namespace AmazonDataExchange.Requests.Operations;

/// <summary>
/// The inputs of the ListReceivedDataGrants operation.
/// </summary>
public sealed record ListReceivedDataGrantsRequest
{
    /// <summary>
    /// The maximum number of results to be included in the next page.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The pagination token used to retrieve the next page of results for this operation.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The acceptance state of the data grants to list.
    /// </summary>
    public IReadOnlyList<string>? AcceptanceState { get; init; }
}
