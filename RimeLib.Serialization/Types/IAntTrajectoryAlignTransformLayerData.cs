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
	/// AntTrajectoryAlignTransformLayerData, declared in Casablanca, Glacier, Kingston, Pamplona, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Pamplona, Tunguska.<br/>
	/// </remarks>
	public interface IAntTrajectoryAlignTransformLayerData :
		IDiceTransformLayerData
	{
		/// <remarks>
		/// ChildBoneName: 'CString' in Casablanca, Glacier, Kingston, Pamplona, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston, Pamplona, Tunguska, none in Glacier.<br/>
		/// Default: "" in Casablanca, Glacier, Kingston, Pamplona, Tunguska.<br/>
		/// </remarks>
		string ChildBoneName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlignWeight: 'FloatTrackData' in Casablanca, Glacier, Kingston, Pamplona, Tunguska.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Pamplona, Tunguska.<br/>
		/// </remarks>
		IFloatTrackData? AlignWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BuiltFullAlignTransforms: 'BuiltFullAlignTransform[]' in Casablanca, Glacier, Kingston, Pamplona, Tunguska.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Pamplona, Tunguska.<br/>
		/// </remarks>
		IList<IBuiltFullAlignTransform> BuiltFullAlignTransforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlignAxisX: 'Boolean' in Casablanca, Glacier, Kingston, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Pamplona, Tunguska, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston, Pamplona, Tunguska.<br/>
		/// </remarks>
		bool AlignAxisX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlignAxisY: 'Boolean' in Casablanca, Glacier, Kingston, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Pamplona, Tunguska, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston, Pamplona, Tunguska.<br/>
		/// </remarks>
		bool AlignAxisY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlignAxisZ: 'Boolean' in Casablanca, Glacier, Kingston, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Pamplona, Tunguska, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston, Pamplona, Tunguska.<br/>
		/// </remarks>
		bool AlignAxisZ
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
