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
	/// MessageContent, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IMessageContent
	{
		/// <summary>
		/// The type of MessageContent.cTA, which differs between games.
		/// </summary>
		/// <remarks>
		/// I_type_0x56a214ff: '_type_0x56a214ff' from Dingo.<br/>
		/// I_type_0xb0fbddde: '_type_0xb0fbddde' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union cTAUnion(I_type_0x56a214ff, I_type_0xb0fbddde);

		/// <remarks>
		/// cTA: '_type_0x56a214ff' in Dingo, '_type_0xb0fbddde' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { ButtonLabel: "", ButtonInputType: 0 } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		cTAUnion cTA
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Body: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string Body
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Subject: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string Subject
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x35878e8b: 'UIRedeemerKey' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IUIRedeemerKey? _field_0x35878e8b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MessageContext: 'MessageContext' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		MessageContext MessageContext
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MessageType: 'MessageContentType' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		MessageContentType MessageType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6b5eefe8: 'UIRedeemerKey' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IUIRedeemerKey? _field_0x6b5eefe8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
