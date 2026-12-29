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
	/// BlackboardComponentData, declared in Beyond, Contact, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Glacier.<br/>
	/// </remarks>
	public interface IBlackboardComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// InitValues: 'BlackboardInitKey[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IBlackboardInitKey?> InitValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blackboards: 'BlackboardData[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IBlackboardData> Blackboards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlackboardParsers: 'BlackboardParserData[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IBlackboardParserData?> BlackboardParsers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlackboardComponentInitialBlackboardElements: 'BlackboardComponentInitialBlackboardElement[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IBlackboardComponentInitialBlackboardElement> BlackboardComponentInitialBlackboardElements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitKeyValues: 'BlackboardInitKeyAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBlackboardInitKeyAsset? InitKeyValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
