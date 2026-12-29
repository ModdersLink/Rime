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
	/// UITabControlBinding, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IUITabControlBinding :
		IUIDataBinding
	{
		/// <remarks>
		/// InputType: 'UIControlInputType' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		UIControlInputType InputType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TabLinkageID: 'CString' in DAI.<br/>
		/// Flags: LayoutImmutable in DAI.<br/>
		/// Default: "W_TabControl_DefaultTab" in DAI.<br/>
		/// </remarks>
		string TabLinkageID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinimumTabSize: 'UInt32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		uint MinimumTabSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TabData: 'UIDataSourceInfo' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in DAI.<br/>
		/// </remarks>
		IUIDataSourceInfo TabData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SetSelectedTab: 'UIDataSourceInfo' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in DAI.<br/>
		/// </remarks>
		IUIDataSourceInfo SetSelectedTab
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultSelectedTab: 'UIDataSourceInfo' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in DAI.<br/>
		/// </remarks>
		IUIDataSourceInfo DefaultSelectedTab
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EqualSizeTabs: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool EqualSizeTabs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreInvalidTabSelection: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool IgnoreInvalidTabSelection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
