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
	/// ManCoverageInitNodeData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IManCoverageInitNodeData :
		IFootballTaskNodeData
	{
		/// <remarks>
		/// OutputManCoverageTechniqueBinding: 'BlackboardManCoverageTechniqueId' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// </remarks>
		BlackboardManCoverageTechniqueId OutputManCoverageTechniqueBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputLeverageBinding: 'BlackboardLeverageId' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		BlackboardLeverageId OutputLeverageBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputAssignedManReceiver: 'BTBlackboardValueData' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IBTBlackboardValueData OutputAssignedManReceiver
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputManCoverageTechnique: 'BTBlackboardValueData' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IBTBlackboardValueData OutputManCoverageTechnique
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
