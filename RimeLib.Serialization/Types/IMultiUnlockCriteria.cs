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
	/// MultiUnlockCriteria, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IMultiUnlockCriteria :
		IBaseUnlockCriteria
	{
		/// <remarks>
		/// UnlockCriteriaConditionType: 'UnlockCriteriaConditionType' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0 in Walrus.<br/>
		/// </remarks>
		UnlockCriteriaConditionType UnlockCriteriaConditionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockCriteria: 'BaseUnlockCriteria[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<IBaseUnlockCriteria?> UnlockCriteria
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
