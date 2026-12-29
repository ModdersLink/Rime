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
	/// UIBreadCrumbDataBinding, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IUIBreadCrumbDataBinding :
		IUIDataBinding
	{
		/// <remarks>
		/// UIBreadCrumbSource: 'UIDataSourceInfo' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in DAI.<br/>
		/// </remarks>
		IUIDataSourceInfo UIBreadCrumbSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Spacing: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 15 in DAI.<br/>
		/// </remarks>
		int Spacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveCrumbs: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool InteractiveCrumbs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
