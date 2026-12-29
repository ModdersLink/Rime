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
	/// CoverBakeResult, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface ICoverBakeResult
	{
		/// <remarks>
		/// buildsignature: 'CoverBakeBuildsignature' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { GridOrigin: { X: 0.0, Y: 0.0, Z: 0.0 }, _field_0xef8d3a9f: 0, CellSize: 0.0, CellHeight: 0.0, AgentMaxClimb: 0.0, AgentHeight: 0.0, AgentMaxSlope: 0.0, _field_0xee36975f: 0, AgentRadius: 0.0, Version: 0 } in Glacier.<br/>
		/// </remarks>
		ICoverBakeBuildsignature buildsignature
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x80f9e9f3: 'UInt32[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<uint> _field_0x80f9e9f3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Buffer: 'UInt8[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<byte> Buffer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CellIds: 'UInt64[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ulong> CellIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
