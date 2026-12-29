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
	/// EATQueueActionData, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// Default of EATActionData.ControlsLifetime: false in Dingo.<br/>
	/// </remarks>
	public interface IEATQueueActionData :
		IEATActionData
	{
		/// <remarks>
		/// Branch: 'EATBranchReference' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IEATBranchReference? Branch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Priority: 'EATQueuePriority' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 1 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		EATQueuePriority Priority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
