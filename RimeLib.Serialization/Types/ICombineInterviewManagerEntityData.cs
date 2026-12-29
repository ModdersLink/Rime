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
	/// CombineInterviewManagerEntityData, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden26.<br/>
	/// </remarks>
	public interface ICombineInterviewManagerEntityData :
		IEntityData
	{
		/// <remarks>
		/// Questions: 'CombineInterviewQuestion[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<ICombineInterviewQuestion> Questions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CAP_Pos: 'AvatarPosition_DBE' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 63 in Madden26.<br/>
		/// </remarks>
		AvatarPosition_DBE CAP_Pos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
