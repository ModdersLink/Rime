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
	/// AnimatedAimBinding, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Blittable | ValueType in Kingston.<br/>
	/// </remarks>
	public interface IAnimatedAimBinding
	{
		/// <remarks>
		/// AnimatedAimRotationFactor: 'AntRef' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Blittable in Kingston.<br/>
		/// Default: { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef AnimatedAimRotationFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimatedCameraFactor: 'AntRef' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Blittable in Kingston.<br/>
		/// Default: { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef AnimatedCameraFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimatedCameraAimOverride: 'AntRef' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Blittable in Kingston.<br/>
		/// Default: { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef AnimatedCameraAimOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
