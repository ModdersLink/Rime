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
	/// WSPersistenceData, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IWSPersistenceData :
		IPersistenceData
	{
		/// <remarks>
		/// LeaverPenalties: 'LeaverPenaltyInfo[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<ILeaverPenaltyInfo> LeaverPenalties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForfeitGameModes: 'CString[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<string> ForfeitGameModes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultLeaverPenalty: 'Int32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 15 in Incom.<br/>
		/// </remarks>
		int DefaultLeaverPenalty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LobbyLeaverPenalty: 'Int32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 5 in Incom.<br/>
		/// </remarks>
		int LobbyLeaverPenalty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeaverPenaltyDecay: 'Int32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: -5 in Incom.<br/>
		/// </remarks>
		int LeaverPenaltyDecay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForfeitMMRLossReduction: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.5 in Incom.<br/>
		/// </remarks>
		float ForfeitMMRLossReduction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
