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
	/// UIScreenAsset, declared in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUIScreenAsset :
		IUIViewBaseAsset,
		IUIGraphAsset
	{
		/// <remarks>
		/// SwfPath: 'CString' in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: "" in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		string SwfPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Purpose: 'UIScreenPurpose' in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: 0 in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		UIScreenPurpose Purpose
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OccludeOuterArea: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: true in DAI.<br/>
		/// </remarks>
		bool OccludeOuterArea
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UIAsset: 'UIAsset' in Havana, Jupiter, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: none in Havana, Jupiter, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		IUIAsset? UIAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FocusChange: 'UIFocusChange' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { IncreaseFocusAction: 26, DecreaseFocusAction: 26 } in NFS12.<br/>
		/// </remarks>
		IUIFocusChange FocusChange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Visibility: 'UIDataSourceInfo' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { DataCategory: null, DataKey: 0 } in NFS12.<br/>
		/// </remarks>
		IUIDataSourceInfo Visibility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultVisibility: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: true in NFS12.<br/>
		/// </remarks>
		bool DefaultVisibility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExclusiveInput: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: true in NFS12.<br/>
		/// </remarks>
		bool ExclusiveInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
