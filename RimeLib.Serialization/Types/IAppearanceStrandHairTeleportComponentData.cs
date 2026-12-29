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
	/// AppearanceStrandHairTeleportComponentData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IAppearanceStrandHairTeleportComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// JointName: 'CString' in Talladega.<br/>
		/// Flags: LayoutImmutable in Talladega.<br/>
		/// Default: "Head" in Talladega.<br/>
		/// </remarks>
		string JointName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrandHairSlots: 'AppearanceSlot[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IAppearanceSlot?> StrandHairSlots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HairReinitThresholdsEnable: 'AntRef' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Talladega.<br/>
		/// </remarks>
		IAntRef HairReinitThresholdsEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TranslationThresholdReinit: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0.6 in Talladega.<br/>
		/// </remarks>
		float TranslationThresholdReinit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoolDownFrameCount: 'UInt32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 10 in Talladega.<br/>
		/// </remarks>
		uint CoolDownFrameCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SettlingIterationCount: 'UInt32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 10 in Talladega.<br/>
		/// </remarks>
		uint SettlingIterationCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuaternionThresholdReinit: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0.25 in Talladega.<br/>
		/// </remarks>
		float QuaternionThresholdReinit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
