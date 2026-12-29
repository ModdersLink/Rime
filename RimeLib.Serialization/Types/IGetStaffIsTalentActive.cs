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
	/// GetStaffIsTalentActive, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden26.<br/>
	/// </remarks>
	public interface IGetStaffIsTalentActive :
		IFootballBoolProvider
	{
		/// <remarks>
		/// CoachId: 'IntegerProvider' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IIntegerProvider? CoachId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TalentName: 'StringProvider' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IStringProvider? TalentName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
