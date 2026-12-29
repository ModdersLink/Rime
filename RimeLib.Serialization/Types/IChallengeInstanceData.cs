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
	/// ChallengeInstanceData, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface IChallengeInstanceData :
		IAsset
	{
		/// <remarks>
		/// Name: 'CString' in Genesis.<br/>
		/// Flags: LayoutImmutable in Genesis.<br/>
		/// Default: "" in Genesis.<br/>
		/// </remarks>
		new string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Hyperlinks: 'CString[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<string> Hyperlinks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChallengePlb: 'ParticipantLogicBlueprint' in Genesis, Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		IParticipantLogicBlueprint? ChallengePlb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChallengeTypeEntry: 'ChallengeType' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 0 in Genesis, Roboto.<br/>
		/// </remarks>
		ChallengeType ChallengeTypeEntry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
