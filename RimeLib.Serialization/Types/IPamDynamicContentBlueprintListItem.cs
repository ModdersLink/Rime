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
	/// PamDynamicContentBlueprintListItem, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IPamDynamicContentBlueprintListItem :
		IDataContainer
	{
		/// <remarks>
		/// Key: 'UInt32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 0 in Pamplona.<br/>
		/// </remarks>
		uint Key
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Name: 'CString' in Pamplona.<br/>
		/// Flags: LayoutImmutable in Pamplona.<br/>
		/// Default: "" in Pamplona.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LogicType: 'PamDynamicContentType' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 0 in Pamplona.<br/>
		/// </remarks>
		PamDynamicContentType LogicType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blueprint: 'SpatialPrefabBlueprint' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		ISpatialPrefabBlueprint? Blueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapMarkerDefinition: 'PamUIMapMarkerDefinition' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IPamUIMapMarkerDefinition? MapMarkerDefinition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
