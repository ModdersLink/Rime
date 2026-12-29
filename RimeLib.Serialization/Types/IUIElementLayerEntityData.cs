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
	/// UIElementLayerEntityData, declared in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IUIElementLayerEntityData :
		IEntityData
	{
		/// <remarks>
		/// InclusionSettings: 'UIElementInclusionSettings' in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { CustomInclusionCritera: null, IsSDLayer: true, IsSingleplayerLayer: true, InvertCustomInclusionCriteriaCheck: false, IsNotCoopLayer: true, IsHDLayer: true, IsMultiplayerLayer: true, IsCoopLayer: true } in Beyond, Excalibur, FC25, FC26, Kingston, { CustomInclusionCritera: null, IsSingleplayerLayer: true, IsMultiplayerLayer: true, InvertCustomInclusionCriteriaCheck: false, IsSDLayer: true, IsHDLayer: true } in Casablanca, { CustomInclusionCritera: null, IsSingleplayerLayer: true, IsMultiplayerLayer: true, IsSDLayer: true, IsHDLayer: true } in Contact, DAI, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, { CustomInclusionCritera: null, IsSingleplayerLayer: true, IsMultiplayerLayer: true, IsWin32Layer: true, IsXenonLayer: true, IsPs3Layer: true, IsGen4aLayer: true, IsGen4bLayer: true, IsSDLayer: true, IsHDLayer: true, IsAdvanced: false } in Havana, Warsaw, { CustomInclusionCritera: null, IsSingleplayerLayer: true, IsMultiplayerLayer: true, IsWin32Layer: true, IsXenonLayer: true, IsPs3Layer: true, IsGen4aLayer: true, IsGen4bLayer: true, IsSDLayer: true, IsHDLayer: true } in Jupiter, PVZGW1, { CustomInclusionCritera: null, IsSDLayer: true, IsCoopLayer: true, InvertCustomInclusionCriteriaCheck: false, IsHDLayer: true, IsNotCoopLayer: true, IsMultiplayerLayer: true, IsSingleplayerLayer: true } in Morrison, { CustomInclusionCritera: null, IsMultiplayerLayer: true, IsSingleplayerLayer: true, IsCoopLayer: true, IsNotCoopLayer: true, IsSDLayer: true, IsHDLayer: true } in PVZGW3, { CustomInclusionCritera: null, IsMultiplayerLayer: true, IsNotCoopLayer: true, IsHDLayer: true, IsCoopLayer: true, IsSDLayer: true, IsSingleplayerLayer: true } in Roboto, { CustomInclusionCritera: null, IsSingleplayerLayer: true, IsMultiplayerLayer: true, IsSDLayer: true, IsHDLayer: true, IsARLayer: true } in Whiteshark.<br/>
		/// </remarks>
		IUIElementInclusionSettings InclusionSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InternalLayerName: 'CString' in Beyond, Contact, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, none in FC26.<br/>
		/// Default: "" in Beyond, Contact, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		string InternalLayerName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Elements: 'GameObjectData[]' in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IGameObjectData?> Elements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Visible: 'Boolean' in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in FC26.<br/>
		/// Default: true in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool Visible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LayerName: 'CString' in DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: "" in DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string LayerName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisibilityDataSource: 'UICompareDataSource' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: none in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Default: { DataCategory: null, DataKey: 0, SchematicsProperty: "", CompareValue: "" } in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IUICompareDataSource VisibilityDataSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
