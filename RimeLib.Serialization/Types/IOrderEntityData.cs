///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// OrderEntityData, declared in MOHW, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW, Venice.<br/>
	/// </remarks>
	public interface IOrderEntityData :
		IEntityData
	{
		/// <remarks>
		/// SoldierTags: 'CString[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<string> SoldierTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierTagHashes: 'UInt32[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<uint> SoldierTagHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugName: 'CString' in MOHW, Venice.<br/>
		/// Flags: LayoutImmutable in MOHW, Venice.<br/>
		/// Default: "" in MOHW, Venice.<br/>
		/// </remarks>
		string DebugName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IssueOrderDelay: 'Float32' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 0.0 in Venice.<br/>
		/// </remarks>
		float IssueOrderDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnCompleteTimeOut: 'Float32' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 0.0 in Venice.<br/>
		/// </remarks>
		float OnCompleteTimeOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnFailedTimeOut: 'Float32' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 0.0 in Venice.<br/>
		/// </remarks>
		float OnFailedTimeOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: true in Venice.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoSpawnSoldierOnOrderIssue: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool AutoSpawnSoldierOnOrderIssue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReadinessOnStart: 'ReadinessLevel' in MOHW, Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// Default: 3 in Venice.<br/>
		/// </remarks>
		ReadinessLevel ReadinessOnStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
