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
	/// AwardChallengeData, declared in Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Whiteshark.<br/>
	/// Default of AwardData.AwardType: 1 in Whiteshark.<br/>
	/// Default of AwardData.MaxRepetitions: 0 in Whiteshark.<br/>
	/// Default of AwardData.ActiveOnCreation: false in Whiteshark.<br/>
	/// Default of AbstractAwardData.AwardGroup: 2 in Whiteshark.<br/>
	/// </remarks>
	public interface IAwardChallengeData :
		IAwardData
	{
		/// <remarks>
		/// ChallengeType: 'ChallengeType' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0 in Whiteshark.<br/>
		/// </remarks>
		ChallengeType ChallengeType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChallengeCategory: 'ChallengeCategory' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0 in Whiteshark.<br/>
		/// </remarks>
		ChallengeCategory ChallengeCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Licenses: 'CString[]' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// </remarks>
		new IList<string> Licenses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiredLicense: 'CString' in Whiteshark.<br/>
		/// Flags: LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		string RequiredLicense
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChallengeDependencies: 'AwardChallengeData[]' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// </remarks>
		IList<IAwardChallengeData?> ChallengeDependencies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
