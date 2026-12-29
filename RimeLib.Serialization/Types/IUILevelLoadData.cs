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
	/// UILevelLoadData, declared in Casablanca, DAI, Havana, Jupiter, PVZGW1, PVZGW2, PVZGW3, Talladega, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, DAI, Havana, Jupiter, PVZGW1, PVZGW2, PVZGW3, Talladega, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IUILevelLoadData :
		IDataContainer,
		ILevelDescriptionComponent
	{
		/// <remarks>
		/// LoadingMovieGuid: 'Guid' in Casablanca, DAI, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Casablanca, DAI, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		Guid LoadingMovieGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadingMovieVOGuid: 'Guid' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Casablanca, Tunguska.<br/>
		/// </remarks>
		Guid LoadingMovieVOGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BundleName: 'CString' in Casablanca, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: "" in Casablanca, Tunguska.<br/>
		/// </remarks>
		string BundleName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Configurations: 'UILevelLoadConfiguration[]' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// </remarks>
		IList<IUILevelLoadConfiguration> Configurations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeToWhite: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool FadeToWhite
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasLoadingMovie: 'Boolean' in Casablanca, DAI, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: false in Casablanca, DAI, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool HasLoadingMovie
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasLoadingMovieVO: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool HasLoadingMovieVO
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScreenDataPath: 'CString' in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
		/// Flags: LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
		/// Default: "" in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
		/// </remarks>
		string ScreenDataPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WidgetDataPath: 'CString' in DAI, Havana, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
		/// Flags: LayoutImmutable in DAI, Havana, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
		/// Default: "" in DAI, Havana, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
		/// </remarks>
		string WidgetDataPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImagePaths: 'CString[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<string> ImagePaths
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameTipEntries: 'GameTipEntry[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IGameTipEntry> GameTipEntries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CodexTipCategoryTitleStringIds: 'Int32[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<int> CodexTipCategoryTitleStringIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameModeData: 'UILevelLoadGameModeData[]' in Havana, PVZGW1, PVZGW2, PVZGW3, Talladega, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, PVZGW2, PVZGW3, Talladega, Warsaw.<br/>
		/// </remarks>
		IList<IUILevelLoadGameModeData> GameModeData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RootWidgetDataPath: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string RootWidgetDataPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Generic: 'LoadingScreenClass' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// Default: { Color: { x: 1.0, y: 1.0, z: 1.0 }, LoadingTextureIds: null, LoadingTipCategories: null } in Jupiter.<br/>
		/// </remarks>
		ILoadingScreenClass Generic
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Racer: 'LoadingScreenClass' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// Default: { Color: { x: 1.0, y: 1.0, z: 1.0 }, LoadingTextureIds: null, LoadingTipCategories: null } in Jupiter.<br/>
		/// </remarks>
		ILoadingScreenClass Racer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Cop: 'LoadingScreenClass' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// Default: { Color: { x: 1.0, y: 1.0, z: 1.0 }, LoadingTextureIds: null, LoadingTipCategories: null } in Jupiter.<br/>
		/// </remarks>
		ILoadingScreenClass Cop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TipSeparatorTextureId: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string TipSeparatorTextureId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TipLifetime: 'Float32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 3.0 in Jupiter.<br/>
		/// </remarks>
		float TipLifetime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TipOverlapTime: 'Float32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 0.0 in Jupiter.<br/>
		/// </remarks>
		float TipOverlapTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TipEmitters: 'TipEmitterInfo[]' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		IList<ITipEmitterInfo> TipEmitters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasSoundLoop: 'Boolean' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: false in Jupiter.<br/>
		/// </remarks>
		bool HasSoundLoop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScreenData: 'PVZUICppScreenData' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IPVZUICppScreenData? ScreenData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WidgetData: 'RimeWidgetBlueprint' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IRimeWidgetBlueprint? WidgetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimedOverrides: 'UILevelLoadData_TimedOverride[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IUILevelLoadData_TimedOverride?> TimedOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxLoadingImagesGen4: 'UInt32' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: 2 in Warsaw.<br/>
		/// </remarks>
		uint MaxLoadingImagesGen4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
