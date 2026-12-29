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
	/// TerminationCondition, declared in Beyond, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier.<br/>
	/// </remarks>
	public interface ITerminationCondition :
		IDataContainerPolicyAsset,
		IOwnedDataContainerPolicyAsset
	{
		/// <remarks>
		/// Condition: 'BoolProvider' in Beyond, Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		IBoolProvider? Condition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Description: 'CString' in Beyond, Glacier.<br/>
		/// Flags: LayoutImmutable in Beyond, none in Glacier.<br/>
		/// Default: "" in Beyond, Glacier.<br/>
		/// </remarks>
		string Description
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Result: 'TerminationResult' in Beyond, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Glacier.<br/>
		/// Default: 0 in Beyond, Glacier.<br/>
		/// </remarks>
		TerminationResult Result
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EvaluateOnlyAtStart: 'Boolean' in Beyond, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Glacier.<br/>
		/// </remarks>
		bool EvaluateOnlyAtStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
