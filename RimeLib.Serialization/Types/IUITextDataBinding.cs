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
	/// UITextDataBinding, declared in DAI, Havana, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Havana, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUITextDataBinding :
		IUIDataBinding
	{
		/// <remarks>
		/// StaticText: 'CString' in DAI, Havana, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in DAI, Havana, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: "" in DAI, Havana, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		string StaticText
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextData: 'UIDataSourceInfo' in DAI, Havana, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: none in DAI, Havana, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in DAI, Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		IUIDataSourceInfo TextData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Visibility: 'UIDataSourceInfo' in DAI, Havana, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: none in DAI, Havana, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in DAI, Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		IUIDataSourceInfo Visibility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Refresh: 'Boolean' in DAI, Havana, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: true in DAI, Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		bool Refresh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideDirectAccess: 'Boolean' in DAI, Havana, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: true in DAI, Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		bool OverrideDirectAccess
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
