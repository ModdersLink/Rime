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
	/// CustomizationGroup, declared in PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW3.<br/>
	/// </remarks>
	public interface ICustomizationGroup
	{
		/// <remarks>
		/// Selectables: 'Asset[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IAsset?> Selectables
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroupId: 'CString' in PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW3.<br/>
		/// Default: "" in PVZGW3.<br/>
		/// </remarks>
		string GroupId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Selectable: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool Selectable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
