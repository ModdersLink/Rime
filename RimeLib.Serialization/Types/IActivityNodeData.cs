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
	/// ActivityNodeData, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC26.<br/>
	/// </remarks>
	public interface IActivityNodeData
	{
		/// <remarks>
		/// Activities: 'Activity[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IActivity> Activities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivitiesTransforms: 'LinearTransform[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<ILinearTransform> ActivitiesTransforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsEnabledByCondition: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool IsEnabledByCondition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
