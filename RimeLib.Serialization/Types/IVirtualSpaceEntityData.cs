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
	/// VirtualSpaceEntityData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IVirtualSpaceEntityData :
		IEntityData
	{
		/// <remarks>
		/// Controllable: 'ControllableWrt' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IControllableWrt? Controllable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FBControllable: 'FBControllableWrt' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IFBControllableWrt? FBControllable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VirtualSpaceTypeGuid: 'Guid' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Excalibur.<br/>
		/// </remarks>
		Guid VirtualSpaceTypeGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AddInAllCases: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool AddInAllCases
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
