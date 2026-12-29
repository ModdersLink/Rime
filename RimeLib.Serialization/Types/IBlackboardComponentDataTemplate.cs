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
	/// BlackboardComponentDataTemplate, declared in Beyond, Contact, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Glacier.<br/>
	/// </remarks>
	public interface IBlackboardComponentDataTemplate :
		IGameComponentDataTemplate,
		ITemplate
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
		/// HasInitValues: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool HasInitValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AppendInitValues: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool AppendInitValues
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
		/// AppendBlackboardComponentInitialBlackboardElements: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool AppendBlackboardComponentInitialBlackboardElements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasBlackboardComponentInitialBlackboardElements: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasBlackboardComponentInitialBlackboardElements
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

		/// <remarks>
		/// HasInitKeyValues: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool HasInitKeyValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
