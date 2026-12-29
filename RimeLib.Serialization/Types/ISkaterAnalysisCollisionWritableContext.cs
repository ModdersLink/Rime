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
	/// SkaterAnalysisCollisionWritableContext, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface ISkaterAnalysisCollisionWritableContext :
		IWritableContext
	{
		/// <remarks>
		/// ActiveCollisionQueries: 'SkaterAnalysisCollisionQuery[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<ISkaterAnalysisCollisionQuery> ActiveCollisionQueries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
