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
	/// AwardHonorData, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus, Whiteshark.<br/>
	/// Default of AbstractAwardData.AwardGroup: 4 in Whiteshark.<br/>
	/// </remarks>
	public interface IAwardHonorData :
		IAbstractAwardData
	{
		/// <remarks>
		/// HonorPredicate: 'HonorPredicateKind' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		HonorPredicateKind HonorPredicate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HonorType: 'HonorType' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		HonorType HonorType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameModeName: 'CString' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: "" in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		string GameModeName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HonorId: 'UInt32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		uint HonorId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
