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
	/// CameraModifierComponentData, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface ICameraModifierComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// Binding: 'CameraModifierBinding' in Walrus.<br/>
		/// Flags: Blittable in Walrus.<br/>
		/// Default: { CameraSmallSpaceActive: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Walrus.<br/>
		/// </remarks>
		ICameraModifierBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
