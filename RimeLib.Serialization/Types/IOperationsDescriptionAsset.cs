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
	/// OperationsDescriptionAsset, declared in Casablanca, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska.<br/>
	/// </remarks>
	public interface IOperationsDescriptionAsset :
		IAsset
	{
		/// <summary>
		/// The type of OperationsDescriptionAsset.IntroMovie, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMovieTextureBaseAsset?: 'MovieTextureBaseAsset' from Casablanca.<br/>
		/// IMovieTextureAsset?: 'MovieTextureAsset' from Tunguska.<br/>
		/// </remarks>
		public union IntroMovieUnion(IMovieTextureBaseAsset?, IMovieTextureAsset?);

		/// <remarks>
		/// IntroMovie: 'MovieTextureBaseAsset' in Casablanca, 'MovieTextureAsset' in Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// </remarks>
		IntroMovieUnion IntroMovie
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntroVoiceOver: 'SoundWaveAsset' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// </remarks>
		ISoundWaveAsset? IntroVoiceOver
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Battles: 'OperationsBattle[]' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// </remarks>
		IList<IOperationsBattle> Battles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowEndAfterBattle: 'Int32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		int AllowEndAfterBattle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BattalionCount: 'Int32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		int BattalionCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OperationName: 'CString' in Casablanca, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: "" in Casablanca, Tunguska.<br/>
		/// </remarks>
		string OperationName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OperationNameSID: 'CString' in Casablanca.<br/>
		/// Flags: LayoutImmutable in Casablanca.<br/>
		/// Default: "" in Casablanca.<br/>
		/// </remarks>
		string OperationNameSID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OperationShortDescription: 'CString' in Casablanca, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: "" in Casablanca, Tunguska.<br/>
		/// </remarks>
		string OperationShortDescription
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OperationLongDescription: 'CString' in Casablanca, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: "" in Casablanca, Tunguska.<br/>
		/// </remarks>
		string OperationLongDescription
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OperationIndex: 'Int32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		int OperationIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Team1Faction: 'BFFactionId' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		BFFactionId Team1Faction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Team2Faction: 'BFFactionId' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 1 in Casablanca, Tunguska.<br/>
		/// </remarks>
		BFFactionId Team2Faction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoringMultipliers: 'OperationScoringMultipliers' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Tunguska.<br/>
		/// Default: { MajorWin: 1.0, Win: 1.0, MinorWin: 1.0, MajorLoss: 1.0, Loss: 1.0, MinorLoss: 1.0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IOperationScoringMultipliers ScoringMultipliers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
