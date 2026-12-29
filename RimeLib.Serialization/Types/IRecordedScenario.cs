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
	/// RecordedScenario, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IRecordedScenario :
		IAsset
	{
		/// <remarks>
		/// Info: 'RecordingInfo' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { LevelTeamDataInfos: null, Level: "", GameMode: "" } in Glacier, { Level: "", GameMode: "" } in Kingston.<br/>
		/// </remarks>
		IRecordingInfo Info
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Players: 'RecordedPlayer[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IRecordedPlayer> Players
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartitionGuid: 'Guid' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Glacier.<br/>
		/// </remarks>
		Guid PartitionGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TotalDuration: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float TotalDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
