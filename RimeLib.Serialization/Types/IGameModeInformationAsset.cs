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
	/// GameModeInformationAsset, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IGameModeInformationAsset :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of GameModeInformationAsset.GameModeName, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILocalizedStringId?: 'LocalizedStringId' from Incom, Walrus.<br/>
		/// string: 'CString' from Whiteshark.<br/>
		/// </remarks>
		public union GameModeNameUnion(ILocalizedStringId?, string);

		/// <summary>
		/// The type of GameModeInformationAsset.Size, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILocalizedStringId?: 'LocalizedStringId' from Incom, Walrus.<br/>
		/// string: 'CString' from Whiteshark.<br/>
		/// </remarks>
		public union SizeUnion(ILocalizedStringId?, string);

		/// <summary>
		/// The type of GameModeInformationAsset.GridDescription, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILocalizedStringId?: 'LocalizedStringId' from Incom, Walrus.<br/>
		/// string: 'CString' from Whiteshark.<br/>
		/// </remarks>
		public union GridDescriptionUnion(ILocalizedStringId?, string);

		/// <summary>
		/// The type of GameModeInformationAsset.Description, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILocalizedStringId?: 'LocalizedStringId' from Incom, Walrus.<br/>
		/// string: 'CString' from Whiteshark.<br/>
		/// </remarks>
		public union DescriptionUnion(ILocalizedStringId?, string);

		/// <remarks>
		/// AurebeshGameModeName: 'CString' in Incom, Walrus.<br/>
		/// Flags: LayoutImmutable in Incom, Walrus.<br/>
		/// Default: "" in Incom, Walrus.<br/>
		/// </remarks>
		string AurebeshGameModeName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameModeName: 'LocalizedStringId' in Incom, Walrus, 'CString' in Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		GameModeNameUnion GameModeName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Size: 'LocalizedStringId' in Incom, Walrus, 'CString' in Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		SizeUnion Size
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Levels: 'LevelInformationAsset[]' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<ILevelInformationAsset?> Levels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GridDescription: 'LocalizedStringId' in Incom, Walrus, 'CString' in Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		GridDescriptionUnion GridDescription
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Description: 'LocalizedStringId' in Incom, Walrus, 'CString' in Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		DescriptionUnion Description
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameModeId: 'CString' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: "" in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		string GameModeId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumberOfPlayers: 'Int32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		int NumberOfPlayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AurebeshDescription: 'CString' in Incom, Walrus.<br/>
		/// Flags: LayoutImmutable in Incom, Walrus.<br/>
		/// Default: "" in Incom, Walrus.<br/>
		/// </remarks>
		string AurebeshDescription
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GridImage: 'CString' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: "" in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		string GridImage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GridBlurredImage: 'CString' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: "" in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		string GridBlurredImage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchCountStatCode: 'CString' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: "" in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		string MatchCountStatCode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Complexity: 'GameModeInformationComplexity' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		GameModeInformationComplexity Complexity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DlcLicense: 'CString' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: "" in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		string DlcLicense
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadingScreenBackgroundImageName: 'CString' in Incom.<br/>
		/// Flags: LayoutImmutable in Incom.<br/>
		/// Default: "" in Incom.<br/>
		/// </remarks>
		string LoadingScreenBackgroundImageName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasVehicles: 'Boolean' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: false in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool HasVehicles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasHeroes: 'Boolean' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: false in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool HasHeroes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LargeGameTile: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: false in Incom, Walrus.<br/>
		/// </remarks>
		bool LargeGameTile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
